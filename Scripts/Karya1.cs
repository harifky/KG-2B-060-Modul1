namespace Godot;

using Godot;
using System;
using System.Collections.Generic;

public partial class Karya1 : Node2D
{
	private BentukDasar _bentukDasar = new BentukDasar();
	private Transformasi _transformasi = new Transformasi();

	public override void _Ready()
	{
		ScreenUtils.Initialize(GetViewport()); // Initialize ScreenUtils
		QueueRedraw();
	}

	public override void _Draw()
	{
		MarginPixel();
		MyPersegi();
		MySegitiga();
		MyGaris();
		MyPoint();
	}

	private void MyPersegi(){
		var persegi1 = _bentukDasar.Persegi(100, 100, 50); // Gambar persegi di posisi (100, 100) dengan ukuran 50
		GraphicsUtils.PutPixelAll(this, persegi1, GraphicsUtils.DrawStyle.DotStripDot, ColorUtils.ColorStorage(4), 3, 2);

		var persegipanjang1 = _bentukDasar.PersegiPanjang(200, 150, 80, 40); // Gambar persegi panjang
		GraphicsUtils.PutPixelAll(this, persegipanjang1, GraphicsUtils.DrawStyle.StripStrip, ColorUtils.ColorStorage(3), 3, 2);
	}
	
	private void MySegitiga(){
		var segitiga1 = _bentukDasar.SegitigaSiku(new Vector2(100, 100), 100, 60);
		GraphicsUtils.PutPixelAll(this, segitiga1, GraphicsUtils.DrawStyle.DotStripDot, ColorUtils.ColorStorage(3), 3, 2);
	}
	
	private void MyGaris()
	{
		var garis = _bentukDasar.LineBresenham(50, 50, 200, 150);
		GraphicsUtils.PutPixelAll(this, garis, GraphicsUtils.DrawStyle.DotStripDot, ColorUtils.ColorStorage(2), 3, 2);
	}
	
	private void MyPoint()
	{
		var titik = _bentukDasar.Point(300, 200);

		GraphicsUtils.PutPixelAll(
			this, 
			titik, 
			GraphicsUtils.DrawStyle.DotDot,   // gaya gambar (bisa pilih lainnya)
			ColorUtils.ColorStorage(1),       // warna dari ColorUtils
			3,                                // ukuran "pixel" (radius)
			2                                 // jarak antar pixel (kalau pola strip/dot)
		);
	}


	private void MarginPixel(){
		var margin = _bentukDasar.Margin();
		GraphicsUtils.PutPixelAll(this, margin, GraphicsUtils.DrawStyle.DotDot, ColorUtils.ColorStorage(6));
	}

	public override void _ExitTree()
	{
		NodeUtils.DisposeAndNull(_bentukDasar, "_bentukDasar");
		NodeUtils.DisposeAndNull(_transformasi, "_transformasi");
		base._ExitTree();
	}
	
}	
