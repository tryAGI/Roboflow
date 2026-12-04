
#nullable enable

namespace Roboflow
{
    /// <summary>
    /// Model preprocessing configuration and the request overrides that change these vectors: all of them for classifiers, auto-orient only for pretrained models and CLIP.
    /// </summary>
    public sealed partial class EmbeddingInfoPreprocessing
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}