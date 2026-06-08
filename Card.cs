using Godot;
using System;

public partial class Card : TextureButton
{
	[Export] public int Id; // Định danh loại hình ảnh (ví dụ: 1 là táo, 2 là cam)
	public bool IsFlipped = false;
	public bool IsMatched = false;

	private TextureRect _backside;
	private TextureRect _frontside;

	public override void _Ready()
	{
		_backside = GetNode<TextureRect>("Backside");
		_frontside = GetNode<TextureRect>("Frontside");
	}

	public void Flip()
	{
		if (IsFlipped || IsMatched) return;

		IsFlipped = true;
		_backside.Visible = false;
		_frontside.Visible = true;
	}

	public void Unflip()
	{
		IsFlipped = false;
		_backside.Visible = true;
		_frontside.Visible = false;
	}
}
