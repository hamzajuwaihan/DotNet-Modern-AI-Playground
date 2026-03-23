using Microsoft.Extensions.VectorData;

namespace PersonalDocumentIntelligenceBE;

public class DocumentVector
{
    [VectorStoreKey]
    public Guid Key { get; set; }
    
    [VectorStoreData]
    public string Paragraph { get; set; }
    
    [VectorStoreVector(Dimensions: 1024, DistanceFunction = DistanceFunction.CosineDistance)]
    public ReadOnlyMemory<float> Vector { get; set; }
}