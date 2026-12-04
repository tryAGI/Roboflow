
#nullable enable

namespace Roboflow
{
    /// <summary>
    /// Return one embedding per input image with shared compatibility metadata.
    /// </summary>
    public sealed partial class ImageEmbeddingResponse
    {
        /// <summary>
        /// Unique identifier of inference
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("inference_id")]
        public string? InferenceId { get; set; }

        /// <summary>
        /// The frame id of the image used in inference if the input was a video
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("frame_id")]
        public int? FrameId { get; set; }

        /// <summary>
        /// Time in seconds spent preprocessing images and generating embeddings.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("time")]
        public double? Time { get; set; }

        /// <summary>
        /// Model identity and available package details for this result.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("resolved_model")]
        public global::Roboflow.ResolvedModel? ResolvedModel { get; set; }

        /// <summary>
        /// Feature or logit vectors, one per input image in input order.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("embeddings")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::System.Collections.Generic.IList<double>> Embeddings { get; set; }

        /// <summary>
        /// Model and representation metadata shared by the returned vectors.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("embedding_info")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Roboflow.EmbeddingInfo EmbeddingInfo { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ImageEmbeddingResponse" /> class.
        /// </summary>
        /// <param name="embeddings">
        /// Feature or logit vectors, one per input image in input order.
        /// </param>
        /// <param name="embeddingInfo">
        /// Model and representation metadata shared by the returned vectors.
        /// </param>
        /// <param name="inferenceId">
        /// Unique identifier of inference
        /// </param>
        /// <param name="frameId">
        /// The frame id of the image used in inference if the input was a video
        /// </param>
        /// <param name="time">
        /// Time in seconds spent preprocessing images and generating embeddings.
        /// </param>
        /// <param name="resolvedModel">
        /// Model identity and available package details for this result.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ImageEmbeddingResponse(
            global::System.Collections.Generic.IList<global::System.Collections.Generic.IList<double>> embeddings,
            global::Roboflow.EmbeddingInfo embeddingInfo,
            string? inferenceId,
            int? frameId,
            double? time,
            global::Roboflow.ResolvedModel? resolvedModel)
        {
            this.InferenceId = inferenceId;
            this.FrameId = frameId;
            this.Time = time;
            this.ResolvedModel = resolvedModel;
            this.Embeddings = embeddings ?? throw new global::System.ArgumentNullException(nameof(embeddings));
            this.EmbeddingInfo = embeddingInfo ?? throw new global::System.ArgumentNullException(nameof(embeddingInfo));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ImageEmbeddingResponse" /> class.
        /// </summary>
        public ImageEmbeddingResponse()
        {
        }

    }
}