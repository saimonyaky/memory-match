using Godot;
using System;
using System.Collections.Generic;

public partial class GameManager : Control
{
	private PackedScene _cardScene = GD.Load<PackedScene>("res://Card.tscn");
	
	private GridContainer _grid;
	private List<Card> _selectedCards = new List<Card>();
	private Timer _waitTimer;
	private int _numberOfPairs = 8;

	public override void _Ready()
	{
		_grid = GetNode<GridContainer>("VBoxContainer/GridContainer");
		
		_waitTimer = GetNode<Timer>("Timer");
		_waitTimer.WaitTime = 0.8f;
		_waitTimer.OneShot = true;
		_waitTimer.Timeout += ResetUnmatchedCards;

		SetupGame();
	}

	private void SetupGame()
	{
		// Tạo danh sách các Card
		List<int> cardIds = new List<int>();
		for (int i = 1; i <= _numberOfPairs; i++)
		{
			cardIds.Add(i);
			cardIds.Add(i);
		}
		// Trộn ngẫu nhiên (Shuffle)
		Random rng = new Random();
		int n = cardIds.Count;
		while (n > 1)
		{
			n--;
			int k = rng.Next(n + 1);
			int value = cardIds[k];
			cardIds[k] = cardIds[n];
			cardIds[n] = value;
		}
		// AddChild vào _grid
		foreach (int id in cardIds)
		{
			// Tạo một instance (bản sao) từ Card Scene
			Card cardInstance = _cardScene.Instantiate<Card>();
			
			// Gán ID để sau này kiểm tra 2 lá có khớp không
			cardInstance.Id = id;

			// Load hình ảnh tương ứng cho mặt trước dựa vào ID
			Texture2D frontTexture = GD.Load<Texture2D>($"res://{id}.png");
			
			// Gán texture vào Node Sprite2D có tên "Frontside" bên trong Card
			cardInstance.GetNode<TextureRect>("Frontside").Texture = frontTexture;

			// Kết nối sự kiện khi thẻ bài bị nhấn
			// Sử dụng lambda expression để truyền chính thẻ bài đó vào hàm xử lý
			cardInstance.Pressed += () => OnCardPressed(cardInstance);

			// Thêm lá bài vào GridContainer trên giao diện
			_grid.AddChild(cardInstance);
		}
	}

	private void OnCardPressed(Card card)
	{
		if (_selectedCards.Count >= 2 || card.IsFlipped) return;

		card.Flip();
		_selectedCards.Add(card);

		if (_selectedCards.Count == 2)
		{
			CheckMatch();
		}
	}

	private void CheckMatch()
	{
		if (_selectedCards[0].Id == _selectedCards[1].Id)
		{
			// Khớp nhau!
			_selectedCards[0].IsMatched = true;
			_selectedCards[1].IsMatched = true;
			_selectedCards.Clear();
			// Kiểm tra xem đã thắng chưa ở đây
		}
		else
		{
			// Không khớp, đợi 1 giây rồi lật úp lại
			_waitTimer.Start();
		}
	}

	private void ResetUnmatchedCards()
	{
		foreach (var card in _selectedCards)
		{
			card.Unflip();
		}
		_selectedCards.Clear();
	}
}
