#version 330 core

// Input vertex attributes (locations match your VAO setup)
layout(location = 0) in vec3 aPosition;
layout(location = 3) in vec4 aColor;

// Output to fragment shader
out vec4 vertexColor;

// Uniform for Model-View-Projection matrix
uniform mat4 uMVP;

void main()
{
    gl_Position = uMVP * vec4(aPosition, 1.0); // transform vertex position
    vertexColor = aColor; // pass color to fragment shader
}
