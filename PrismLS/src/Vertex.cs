namespace PrismLS
{
    using OpenTK.Mathematics;

    public struct Vertex
    {
        public Vector3 Position;
        public Vector3 Normal;
        public Vector2 TexCoord;
        public Vector4 Color;

        public Vertex(Vector3 position, Vector3 normal, Vector2 texCoord, Vector4 color)
        {
            Position = position;
            Normal = normal;
            TexCoord = texCoord;
            Color = color;
        }
    }
}
