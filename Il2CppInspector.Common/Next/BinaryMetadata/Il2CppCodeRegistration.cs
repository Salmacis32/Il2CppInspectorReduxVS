using VersionedSerialization.Attributes;

namespace Il2CppInspector.Next.BinaryMetadata;

using InvokerMethod = Il2CppMethodPointer;

[VersionedStruct]
public partial record struct Il2CppCodeRegistration
{
    #region
    [NativeInteger]
    [VersionCondition(LessThan = "24.1")]
    public uint MethodPointersCount;

    [VersionCondition(LessThan = "24.1")]
    public Pointer<Il2CppMethodPointer> MethodPointers;
    #endregion

    [NativeInteger]
    public uint ReversePInvokeWrapperCount;

    public Pointer<Il2CppMethodPointer> ReversePInvokeWrappers;

    #region
    [NativeInteger]
    [VersionCondition(LessThan = "22.0")]
    public uint DelegateWrappersFromManagedToNativeCount;

    [VersionCondition(LessThan = "22.0")]
    public Pointer<Il2CppMethodPointer> DelegateWrappersFromManagedToNative;

    [NativeInteger]
    [VersionCondition(LessThan = "22.0")]
    public uint MarshalingFunctionsCount;

    [VersionCondition(LessThan = "22.0")]
    public Pointer<Il2CppMethodPointer> MarshalingFunctions;
    

    [NativeInteger]
    [VersionCondition(GreaterThan = "21.0", LessThan = "22.0")]
    public uint CcwMarshalingFunctionsCount;

    [VersionCondition(GreaterThan = "21.0", LessThan = "22.0")]
    public Pointer<Il2CppMethodPointer> CcwMarshalingFunctions;
    #endregion

    [NativeInteger]
    public uint GenericMethodPointersCount;

    public Pointer<Il2CppMethodPointer> GenericMethodPointers;

    public Pointer<Il2CppMethodPointer> GenericAdjustorThunks;

    [NativeInteger]
    public uint InvokerPointersCount;

    public Pointer<InvokerMethod> InvokerPointers;

    #region
    [NativeInteger]
    [VersionCondition(LessThan = "24.5")]
    public int CustomAttributeCount;

    [VersionCondition(LessThan = "24.5")]
    public Pointer<Il2CppMethodPointer> CustomAttributeGenerators;

    [NativeInteger]
    [VersionCondition(GreaterThan = "21.0", LessThan = "22.0")]
    public int GuidCount;

    [VersionCondition(GreaterThan = "21.0", LessThan = "22.0")]
    public Pointer<Il2CppGuid> Guids;

    [NativeInteger]
    [VersionCondition(GreaterThan = "22.0", LessThan = "27.2")]
    [VersionCondition(EqualTo = "29.0", IncludingTag = "")]
    public int UnresolvedVirtualCallCount;
    #endregion

    [NativeInteger]
    public uint UnresolvedIndirectCallCount; // UnresolvedVirtualCallCount pre 29.1

    public Pointer<Il2CppMethodPointer> UnresolvedVirtualCallPointers;
        
    #region
    [VersionCondition(EqualTo = "29.0", IncludingTag = "2022")]
    [VersionCondition(EqualTo = "29.0", IncludingTag = "2023")]
    [VersionCondition(GreaterThan = "35.0")]
    public Pointer<Il2CppMethodPointer> UnresolvedInstanceCallWrappers;
    #endregion

    public Pointer<Il2CppMethodPointer> UnresolvedInstanceCallPointers;

    public Pointer<Il2CppMethodPointer> UnresolvedStaticCallPointers;

    [NativeInteger]
    public uint InteropDataCount;

    public Pointer<Il2CppInteropData> InteropData;

    [NativeInteger]
    public uint WindowsRuntimeFactoryCount;

    public Pointer<Il2CppWindowsRuntimeFactoryTableEntry> WindowsRuntimeFactoryTable;

    [NativeInteger]
    public uint CodeGenModulesCount;

    public Pointer<Pointer<Il2CppCodeGenModule>> CodeGenModules;
}