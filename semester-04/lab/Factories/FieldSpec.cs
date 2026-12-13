namespace ElectronicsStore.Factories;

public enum FieldType { String, Int, Double, Bool }

public record FieldSpec(string Key, string Label, FieldType Type, string PropertyName = "");
