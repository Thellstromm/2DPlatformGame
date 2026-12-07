using Microsoft.Xna.Framework;

namespace _2DGame;

public class Camera
{
    private float _offsetX;

    public Matrix Transform => Matrix.CreateTranslation(-_offsetX, 0, 0);

    public void Follow(Rectangle target, int viewportWidth, int levelWidth)
    {
        float targetOffset = target.Center.X - viewportWidth / 2f;
        _offsetX = MathHelper.Clamp(targetOffset, 0, levelWidth - viewportWidth);
    }
}
