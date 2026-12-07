using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;

namespace _2DGame;

public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private Texture2D _pixel;
    private const int LevelWidth = 2400;

    private Player _player;
    private readonly List<Platform> _platforms = new();
    private Camera _camera = new Camera();



    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _pixel = new Texture2D(GraphicsDevice, 1, 1);
        _pixel.SetData(new[] { Color.White });

        _player = new Player(new Vector2(100, 200));
        _platforms.Add(new Platform(0, 400, LevelWidth, 80));
        _platforms.Add(new Platform(250, 320, 150, 20));
        _platforms.Add(new Platform(500, 250, 150, 20));
        _platforms.Add(new Platform(800, 320, 200, 20));
        _platforms.Add(new Platform(1100, 260, 150, 20));
        _platforms.Add(new Platform(1400, 200, 200, 20));
        _platforms.Add(new Platform(1800, 300, 250, 20));
    }

    protected override void Update(GameTime gameTime)
    {
        var kb = Keyboard.GetState();
        if (kb.IsKeyDown(Keys.Escape)) Exit();

        float dt = MathF.Min((float)gameTime.ElapsedGameTime.TotalSeconds, 0.05f);
        _player.Update(dt, kb, _platforms, LevelWidth);
        _camera.Follow(_player.Bounds, GraphicsDevice.Viewport.Width, LevelWidth);

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);

        _spriteBatch.Begin(transformMatrix: _camera.Transform);
        foreach (var platform in _platforms)
            platform.Draw(_spriteBatch, _pixel);
        _player.Draw(_spriteBatch, _pixel);
        _spriteBatch.End();

        base.Draw(gameTime);
    }
}