namespace Bimo.Tools.Attributes.Inputs;

public enum BimoInputKind
{
    Unknown,

    // Core primitive inputs
    String,
    Boolean,
    Number,
    Integer,
    DateTime,
    Color,
    FilePath,
    DirectoryPath,
    CustomSelection,

    // Revit dropdown selections
    CategorySelection,
    LevelSelection,
    ViewSelection,
    ViewFamilyTypeSelection,
    SheetSelection,

    WallTypeSelection,
    FloorTypeSelection,
    RoofTypeSelection,
    CeilingTypeSelection,

    FamilyTypeSelection, // DSRevitNodesUI.FamilyTypes
    ElementClassSelection, // DSRevitNodesUI.ElementTypes (Element Classes)

    StructuralColumnTypeSelection,
    StructuralFramingTypeSelection,

    // Host selections
    ElementSelection,
    ElementsSelection,
    ElementByCategorySelection,
    ElementsByCategorySelection,

    FaceSelection,
    FacesSelection,

    EdgeSelection,
    EdgesSelection,

    PointOnFaceSelection,
    ReferenceOnElementSelection,
    UVOnFaceSelection,

    DividedSurfaceFamiliesSelection,

    // Other dropdown selections (например AdvanceSteel / сторонние)
    DropdownSelection,

    // Append new kinds to preserve existing serialized numeric values.
    FilledRegionTypeSelection,
    ScopeBoxSelection,
    Categories,
    ParameterName,
    CodeBlock,
    Template,
}
