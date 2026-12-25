using UnityEditor.Rendering;
using UnityEngine;

namespace HZ.Editor
{
    // URP still loads its DBufferClear resource when all DBuffer variants
    // are unused. Keep this shader valid without disabling URP stripping.
    public sealed class DBufferClearVariantRetention : IShaderVariantStripper, IShaderVariantStripperSkipper
    {
        public bool active => true;

        public bool SkipShader(Shader shader, ShaderSnippetData snippet)
        {
            return shader.name != "Hidden/Universal Render Pipeline/DBufferClear";
        }

        public bool CanRemoveVariant(Shader shader, ShaderSnippetData snippet, ShaderCompilerData variant)
        {
            return false;
        }
    }
}
