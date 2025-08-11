using OpenTK.Graphics.OpenGL4;
using System;
using System.Runtime.InteropServices;

namespace PrismLS
{
    internal class Mesh
    {
        private VertexArray vao;
        private int vbo, ibo;
        private int indexCount;
        private bool disposed = false;

        public Mesh(Vertex[] vertices, uint[] indices)
        {
            indexCount = indices.Length;

            vao = new VertexArray();
            vbo = GL.GenBuffer();
            ibo = GL.GenBuffer();

            vao.Bind(); 

            GL.BindBuffer(BufferTarget.ArrayBuffer, vbo);
            GL.BufferData(BufferTarget.ArrayBuffer, vertices.Length * System.Runtime.InteropServices.Marshal.SizeOf<Vertex>(), vertices, BufferUsageHint.StaticDraw);

            GL.BindBuffer(BufferTarget.ElementArrayBuffer, ibo);
            GL.BufferData(BufferTarget.ElementArrayBuffer, indices.Length * sizeof(uint), indices, BufferUsageHint.StaticDraw);

            int stride = Marshal.SizeOf<Vertex>();
            vao.SetVertexAttribPointer(0, 3, VertexAttribPointerType.Float, false, stride, 0);
            vao.SetVertexAttribPointer(1, 3, VertexAttribPointerType.Float, false, stride, 3 * sizeof(float));
            vao.SetVertexAttribPointer(2, 2, VertexAttribPointerType.Float, false, stride, 6 * sizeof(float));
            vao.SetVertexAttribPointer(3, 4, VertexAttribPointerType.Float, false, stride, 8 * sizeof(float));

            vao.Unbind();
        }
        public void Draw()
        {
            vao.Bind();
            GL.DrawElements(PrimitiveType.Triangles, indexCount, DrawElementsType.UnsignedInt, 0);
        }
        public void Dispose()
        {
            if (!disposed)
            {
                vao.Dispose();
                GL.DeleteBuffer(vbo);
                GL.DeleteBuffer(ibo);
                disposed = true;
            }
        }
    }
}

