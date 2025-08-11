using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace PrismLS
{
    public class Window : GameWindow
    {
        private Vertex[] vertices = new Vertex[]
        {
            new Vertex(new Vector3(0f, 0.5f, 0f), Vector3.UnitZ, new Vector2(0.5f, 1f), new Vector4(1f, 0f, 0f, 1f)), // top red
            new Vertex(new Vector3(0.5f, -0.5f, 0f), Vector3.UnitZ, new Vector2(1f, 0f), new Vector4(0f, 1f, 0f, 1f)), // right green
            new Vertex(new Vector3(-0.5f, -0.5f, 0f), Vector3.UnitZ, new Vector2(0f, 0f), new Vector4(0f, 0f, 1f, 1f)) // left blue
        };

        private uint[] indices = new uint[] { 0, 1, 2 };
        private Mesh mesh;
        private Shader shader;

        public Window(int windowWidth, int windowHeight, string title)
            : base(GameWindowSettings.Default, new NativeWindowSettings() { Size = (windowWidth, windowHeight), Title = title })
        { }

        protected override void OnLoad()
        {
            base.OnLoad();
            GL.ClearColor(0.1f, 0.1f, 0.1f, 1.0f);

            // Load your shader, create your mesh here
            shader = new Shader("shaders/vertex.glsl", "shaders/fragment.glsl");
            mesh = new Mesh(vertices, indices); // your triangle example vertices & indices
        }

        protected override void OnUpdateFrame(FrameEventArgs args)
        {
            base.OnUpdateFrame(args);
            // Update logic and input handling here
        }

        protected override void OnRenderFrame(FrameEventArgs args)
        {
            base.OnRenderFrame(args);
            GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);

            //Matrix4 mvp = projection * view * model;
            Matrix4 mvp = Matrix4.Identity;
            shader.Use();
            shader.SetMatrix4("uMVP", mvp);
            mesh.Draw();

            SwapBuffers();
        }

        protected override void OnUnload()
        {
            base.OnUnload();
            mesh.Dispose();
            shader.Dispose();
        }
    }

}
