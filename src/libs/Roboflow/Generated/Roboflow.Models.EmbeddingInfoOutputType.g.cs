
#nullable enable

namespace Roboflow
{
    /// <summary>
    /// Whether vectors contain features (a classifier's input to its final linear layer, or a pretrained model's embedding) or a classifier's logits before Softmax/Sigmoid.<br/>
    /// Default Value: feature_vector
    /// </summary>
    public enum EmbeddingInfoOutputType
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
    public static class EmbeddingInfoOutputTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this EmbeddingInfoOutputType value)
        {
            return value switch
            {
                EmbeddingInfoOutputType.FeatureVector => "feature_vector",
                EmbeddingInfoOutputType.Logits => "logits",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static EmbeddingInfoOutputType? ToEnum(string value)
        {
            return value switch
            {
                "feature_vector" => EmbeddingInfoOutputType.FeatureVector,
                "logits" => EmbeddingInfoOutputType.Logits,
                _ => null,
            };
        }
    }
}