using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace _2DGame;

public class Player
{
    private const int Size = 40;
    private const float Speed = 250f;
    private const float Gravity = 1200f;
    private const float JumpSpeed = -500f;

    private Vector2 _position;
    private float _velocityY;
    private bool _onGround;

    public Rectangle Bounds =>
        new Rectangle((int)_position.X, (int)_position.Y, Size, Size);

    public Player(Vector2 startPosition)
    {
        _position = startPosition;
    }

    public void Update(float dt, KeyboardState kb,
    List<Platform> platforms, int screenWidth)
    {
        MoveHorizontally(dt, kb, platforms, screenWidth);
        MoveVertically(dt, kb, platforms);
    }

    private void MoveHorizontally(float dt, KeyboardState kb,
    List<Platform> platforms, int screenWidth)
    {
        float previousX = _position.X;

        if (kb.IsKeyDown(Keys.Left) || kb.IsKeyDown(Keys.A))
            _position.X -= Speed * dt;
        if (kb.IsKeyDown(Keys.Right) || kb.IsKeyDown(Keys.D))
            _position.X += Speed * dt;

        foreach (var platform in platforms)
        {
            if (!Bounds.Intersects(platform.Bounds))
                continue;

            if (_position.X > previousX)
                _position.X = platform.Bounds.Left - Size;
            else if (_position.X < previousX)
                _position.X = platform.Bounds.Right;
        }

        _position.X = MathHelper.Clamp(_position.X, 0, screenWidth - Size);
    }

    private void MoveVertically(float dt, KeyboardState kb, List<Platform> platforms)
    {
        if ((kb.IsKeyDown(Keys.Space) || kb.IsKeyDown(Keys.Up)) && _onGround)
            _velocityY = JumpSpeed;

        float previousTop = _position.Y;
        float previousBottom = _position.Y + Size;

        _velocityY += Gravity * dt;
        _position.Y += _velocityY * dt;
        _onGround = false;

        float newTop = _position.Y;
        float newBottom = _position.Y + Size;

        foreach (var platform in platforms)
        {
            bool overlapsX = _position.X + Size > platform.Bounds.Left
                          && _position.X < platform.Bounds.Right;

            if (!overlapsX)
                continue;

            bool landed = _velocityY >= 0
                       && previousBottom <= platform.Bounds.Top
                       && newBottom >= platform.Bounds.Top;

            bool hitHead = _velocityY < 0
                        && previousTop >= platform.Bounds.Bottom
                        && newTop <= platform.Bounds.Bottom;

            if (landed)
            {
                _position.Y = platform.Bounds.Top - Size;
                _velocityY = 0;
                _onGround = true;
            }
            else if (hitHead)
            {
                _position.Y = platform.Bounds.Bottom;
                _velocityY = 0;
            }
        }
    }

    public void Draw(SpriteBatch spriteBatch, Texture2D pixel)
    {
        spriteBatch.Draw(pixel, Bounds, Color.BlueViolet);
    }
}
