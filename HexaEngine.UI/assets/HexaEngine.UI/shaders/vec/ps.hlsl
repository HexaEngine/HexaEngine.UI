// Based on: http://wdobbie.com/post/gpu-text-rendering-with-vector-textures/
// And https://github.com/GreenLightning/gpu-font-rendering
// Root classification and coverage weighting follow Eric Lengyel's Slug algorithm.

/*
	MIT License

	Copyright(c) 2022 Green Lightning

	Permission is hereby granted, free of charge, to any person obtaining a copy
	of this software and associated documentation files(the "Software"), to deal
	in the Software without restriction, including without limitation the rights
	to use, copy, modify, merge, publish, distribute, sublicense, and /or sell
	copies of the Software, and to permit persons to whom the Software is
	furnished to do so, subject to the following conditions :

	The above copyright notice and this permission notice shall be included in all
	copies or substantial portions of the Software.

	THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
	IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
	FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT.IN NO EVENT SHALL THE
	AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
	LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
	OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
	SOFTWARE.
*/

cbuffer CBSolidColorBrush
{
	float4 color;
}

struct PSIn
{
	float4 position : SV_POSITION;
	float2 uv : TEXCOORD;
    nointerpolation uint bufferIndex : COLOR;
};

struct Curve
{
	float2 p0, p1, p2;
};

StructuredBuffer<int2> glyphs;
StructuredBuffer<Curve> curves;

// Must match BandCount in VectorFont.
static const int BandCount = 8;

// Selects the contributing roots from the signs of the control points, which stays
// watertight where neighbouring curves share an end point.
uint rootCode(float y0, float y1, float y2)
{
	uint shift = (asuint(y0) >> 31) | ((asuint(y1) >> 30) & 2) | ((asuint(y2) >> 29) & 4);
	return (0x2E74u >> shift) & 0x0101u;
}

// Accumulates coverage along the +x ray. Coordinates are relative to the pixel center.
void computeCoverage(float inverseDiameter, float2 p0, float2 p1, float2 p2, inout float coverage, inout float weight)
{
	uint code = rootCode(p0.y, p1.y, p2.y);
	if (code == 0) return;

	float2 a = p0 - 2 * p1 + p2;
	float2 b = p0 - p1;

	float t0, t1;
	if (abs(a.y) >= 1.0 / 65536.0)
	{
		float s = sqrt(max(b.y * b.y - a.y * p0.y, 0.0));
		t0 = (b.y - s) / a.y;
		t1 = (b.y + s) / a.y;
	}
	else
	{
		t0 = 0.5 * p0.y / b.y;
		t1 = t0;
	}

	if (code & 1)
	{
		float x = ((a.x * t0 - 2.0 * b.x) * t0 + p0.x) * inverseDiameter;
		coverage += saturate(x + 0.5);
		weight = max(weight, saturate(1.0 - abs(x) * 2.0));
	}

	if (code > 1)
	{
		float x = ((a.x * t1 - 2.0 * b.x) * t1 + p0.x) * inverseDiameter;
		coverage -= saturate(x + 0.5);
		weight = max(weight, saturate(1.0 - abs(x) * 2.0));
	}
}

float2 rotate(float2 v) {
	return float2(v.y, -v.x);
}

float4 main(PSIn input) : SV_TARGET
{
	float2 uv = input.uv;

	// Inverse of the diameter of a pixel in uv units for anti-aliasing.
	float2 inverseDiameter = 1.0 / fwidth(uv);

	float2 bandMin = asfloat(glyphs[input.bufferIndex]);
	float2 bandScale = asfloat(glyphs[input.bufferIndex + 1]);
	int2 band = clamp(int2((uv - bandMin) * bandScale), 0, BandCount - 1);

	int2 horizontal = glyphs[input.bufferIndex + 2 + band.y];
	int2 vertical = glyphs[input.bufferIndex + 2 + BandCount + band.x];

	float coverageX = 0;
	float weightX = 0;
	for (int i = 0; i < horizontal.y; i++)
	{
		Curve curve = curves[horizontal.x + i];

		float2 p0 = curve.p0 - uv;
		float2 p1 = curve.p1 - uv;
		float2 p2 = curve.p2 - uv;

		if (max(p0.x, max(p1.x, p2.x)) * inverseDiameter.x < -0.5) break;

		computeCoverage(inverseDiameter.x, p0, p1, p2, coverageX, weightX);
	}

	float coverageY = 0;
	float weightY = 0;
	for (int j = 0; j < vertical.y; j++)
	{
		Curve curve = curves[vertical.x + j];

		float2 p0 = curve.p0 - uv;
		float2 p1 = curve.p1 - uv;
		float2 p2 = curve.p2 - uv;

		if (max(p0.y, max(p1.y, p2.y)) * inverseDiameter.y < -0.5) break;

		computeCoverage(inverseDiameter.y, rotate(p0), rotate(p1), rotate(p2), coverageY, weightY);
	}

	// Favor the ray that crosses an edge inside this pixel; the other one only sees a hard step.
	float weighted = abs(coverageX * weightX + coverageY * weightY) / max(weightX + weightY, 1.0 / 65536.0);
	float solid = min(abs(coverageX), abs(coverageY));
	float alpha = saturate(max(weighted, solid));

	return float4(color.rgb, color.a * alpha);
}
