namespace EverythingMonitor.Interop;

internal enum PropertyValueType : uint
{
    Null = 0,
    Byte = 1,
    Word = 2,
    DWord = 3,
    DWordFixedQ1K = 4,
    UInt64 = 5,
    UInt128 = 6,
    Dimensions = 7,
    Text = 8,
    TextList = 9,
    TextReference = 10,
    Count = 11,
    Int32FixedQ1K = 12,
    Int32FixedQ1M = 13,
    FolderReference = 14,
    ItemReference = 15,
    Blob8 = 16,
    DWordWithText = 17,
    WordWithText = 18,
    Blob16 = 19,
    ByteWithText = 20,
    PropVariant = 21,
}
