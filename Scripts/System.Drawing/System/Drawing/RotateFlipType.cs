namespace System.Drawing;

public enum RotateFlipType
{
	Rotate180FlipNone = 2,
	Rotate180FlipX = 6,
	Rotate180FlipXY = 0,
	Rotate180FlipY = 4,
	Rotate270FlipNone = 3,
	Rotate270FlipX = 7,
	Rotate270FlipXY = 1,
	Rotate270FlipY = 5,
	Rotate90FlipNone = Rotate270FlipXY,
	Rotate90FlipX = Rotate270FlipY,
	Rotate90FlipXY = Rotate270FlipNone,
	Rotate90FlipY = Rotate270FlipX,
	RotateNoneFlipNone = Rotate180FlipXY,
	RotateNoneFlipX = Rotate180FlipY,
	RotateNoneFlipXY = Rotate180FlipNone,
	RotateNoneFlipY = Rotate180FlipX
}
