
#nullable enable

namespace Roboflow
{
    /// <summary>
    /// Feature Vector: input to a classifier's final linear layer, or the image embedding of a pretrained embedding model. Logits: a classifier's final layer output before Softmax or Sigmoid; pretrained embedding models have none.<br/>
    /// Default Value: feature_vector
    /// </summary>
    public enum ImageEmbeddingRequestOutputType
    {
        /// <summary>
        ///
        /// </summary>
        FeatureVector,
        /// <summary>
        ///
        /// </summary>
        Logits,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ImageEmbeddingRequestOutputTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ImageEmbeddingRequestOutputType value)
        {
            return value switch
            {
                ImageEmbeddingRequestOutputType.FeatureVector => "feature_vector",
                ImageEmbeddingRequestOutputType.Logits => "logits",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ImageEmbeddingRequestOutputType? ToEnum(string value)
        {
            return value switch
            {
                "feature_vector" => ImageEmbeddingRequestOutputType.FeatureVector,
                "logits" => ImageEmbeddingRequestOutputType.Logits,
                _ => null,
            };
        }
    }
}