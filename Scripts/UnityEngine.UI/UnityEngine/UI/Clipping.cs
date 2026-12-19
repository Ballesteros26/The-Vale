using System.Collections.Generic;

namespace UnityEngine.UI;

public static class Clipping
{
	public static Rect FindCullAndClipWorldRect(List<RectMask2D> rectMaskParents, out bool validRect)
	{
		if (rectMaskParents.Count == 0)
		{
			validRect = false;
			return default;
		}
		Rect canvasRect = rectMaskParents[0].canvasRect;
		float xMin = canvasRect.xMin;
		float xMax = canvasRect.xMax;
		float yMin = canvasRect.yMin;
		float yMax = canvasRect.yMax;
		for (int i = 1; i < rectMaskParents.Count; i++)
		{
			canvasRect = rectMaskParents[i].canvasRect;
			if (xMin < canvasRect.xMin)
			{
				xMin = canvasRect.xMin;
			}
			if (yMin < canvasRect.yMin)
			{
				yMin = canvasRect.yMin;
			}
			if (xMax > canvasRect.xMax)
			{
				xMax = canvasRect.xMax;
			}
			if (yMax > canvasRect.yMax)
			{
				yMax = canvasRect.yMax;
			}
		}
		validRect = xMax > xMin && yMax > yMin;
		if (validRect)
		{
			return new Rect(xMin, yMin, xMax - xMin, yMax - yMin);
		}
		return default;
	}
}
