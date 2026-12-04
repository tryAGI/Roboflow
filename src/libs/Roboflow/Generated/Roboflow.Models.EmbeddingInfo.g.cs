
#nullable enable

namespace Roboflow
{
    /// <summary>
    /// Describe the model and representation defining an embedding space.
    /// </summary>
    public sealed partial class EmbeddingInfo
    {
        /// <summary>
        /// Resolved model ID used to produce the vectors: a classifier version or a pretrained embedding model.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ModelId { get; set; }

        /// <summary>
        /// Versioned definition of the feature or logit extraction boundary.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("feature_definition")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string FeatureDefinition { get; set; }

        /// <summary>
        /// Whether vectors contain features (a classifier's input to its final linear layer, or a pretrained model's embedding) or a classifier's logits before Softmax/Sigmoid.<br/>
        /// Default Value: feature_vector
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("output_type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Roboflow.JsonConverters.EmbeddingInfoOutputTypeJsonConverter))]
        public global::Roboflow.EmbeddingInfoOutputType? OutputType { get; set; }

        /// <summary>
        /// Number of values in each returned vector.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("dimension")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Dimension { get; set; }

        /// <summary>
        /// Normalization applied to the returned vectors; none means raw model output.<br/>
        /// Default Value: none
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("normalization")]
        public string? Normalization { get; set; }

        /// <summary>
        /// Model preprocessing configuration and the request overrides that change these vectors: all of them for classifiers, auto-orient only for pretrained models and CLIP.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("preprocessing")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required object Preprocessing { get; set; }

        /// <summary>
        /// SHA-256 identifier of the model, feature definition, dimension, normalization and preprocessing. Compare vectors only when these identifiers match.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("space_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string SpaceId { get; set; }

        /// <summary>
        /// Model implementation or execution backend that produced the vectors.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("backend")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Backend { get; set; }

        /// <summary>
        /// Model output dtype before conversion to JSON floating-point values.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("precision")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Precision { get; set; }

        /// <summary>
        /// Recovered ONNX tensor name used as the extraction boundary, when available.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("feature_tensor")]
        public string? FeatureTensor { get; set; }

        /// <summary>
        /// SHA-256 digest of the source model artifact used for ONNX extraction, when available.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("source_artifact_sha256")]
        public string? SourceArtifactSha256 { get; set; }

        /// <summary>
        /// Version of the ONNX extraction transform, when applicable.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("transform_version")]
        public int? TransformVersion { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="EmbeddingInfo" /> class.
        /// </summary>
        /// <param name="modelId">
        /// Resolved model ID used to produce the vectors: a classifier version or a pretrained embedding model.
        /// </param>
        /// <param name="featureDefinition">
        /// Versioned definition of the feature or logit extraction boundary.
        /// </param>
        /// <param name="dimension">
        /// Number of values in each returned vector.
        /// </param>
        /// <param name="preprocessing">
        /// Model preprocessing configuration and the request overrides that change these vectors: all of them for classifiers, auto-orient only for pretrained models and CLIP.
        /// </param>
        /// <param name="spaceId">
        /// SHA-256 identifier of the model, feature definition, dimension, normalization and preprocessing. Compare vectors only when these identifiers match.
        /// </param>
        /// <param name="backend">
        /// Model implementation or execution backend that produced the vectors.
        /// </param>
        /// <param name="precision">
        /// Model output dtype before conversion to JSON floating-point values.
        /// </param>
        /// <param name="outputType">
        /// Whether vectors contain features (a classifier's input to its final linear layer, or a pretrained model's embedding) or a classifier's logits before Softmax/Sigmoid.<br/>
        /// Default Value: feature_vector
        /// </param>
        /// <param name="normalization">
        /// Normalization applied to the returned vectors; none means raw model output.<br/>
        /// Default Value: none
        /// </param>
        /// <param name="featureTensor">
        /// Recovered ONNX tensor name used as the extraction boundary, when available.
        /// </param>
        /// <param name="sourceArtifactSha256">
        /// SHA-256 digest of the source model artifact used for ONNX extraction, when available.
        /// </param>
        /// <param name="transformVersion">
        /// Version of the ONNX extraction transform, when applicable.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public EmbeddingInfo(
            string modelId,
            string featureDefinition,
            int dimension,
            object preprocessing,
            string spaceId,
            string backend,
            string precision,
            global::Roboflow.EmbeddingInfoOutputType? outputType,
            string? normalization,
            string? featureTensor,
            string? sourceArtifactSha256,
            int? transformVersion)
        {
            this.ModelId = modelId ?? throw new global::System.ArgumentNullException(nameof(modelId));
            this.FeatureDefinition = featureDefinition ?? throw new global::System.ArgumentNullException(nameof(featureDefinition));
            this.OutputType = outputType;
            this.Dimension = dimension;
            this.Normalization = normalization;
            this.Preprocessing = preprocessing ?? throw new global::System.ArgumentNullException(nameof(preprocessing));
            this.SpaceId = spaceId ?? throw new global::System.ArgumentNullException(nameof(spaceId));
            this.Backend = backend ?? throw new global::System.ArgumentNullException(nameof(backend));
            this.Precision = precision ?? throw new global::System.ArgumentNullException(nameof(precision));
            this.FeatureTensor = featureTensor;
            this.SourceArtifactSha256 = sourceArtifactSha256;
            this.TransformVersion = transformVersion;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="EmbeddingInfo" /> class.
        /// </summary>
        public EmbeddingInfo()
        {
        }

    }
}