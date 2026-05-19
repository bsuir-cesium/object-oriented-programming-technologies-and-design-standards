using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Loader;

namespace ElectronicsStore.Plugins;

public static class PluginLoader
{
    public static void LoadFrom(string pluginsDirectory)
    {
        if (!Directory.Exists(pluginsDirectory))
        {
            Directory.CreateDirectory(pluginsDirectory);
            return;
        }

        foreach (string dll in Directory.GetFiles(pluginsDirectory, "*.dll"))
        {
            try
            {
                var context = new PluginLoadContext(dll);
                Assembly asm = context.LoadFromAssemblyPath(dll);
                RuntimeHelpers.RunModuleConstructor(asm.ManifestModule.ModuleHandle);
                Console.WriteLine($"  [Plugin] Загружен: {Path.GetFileNameWithoutExtension(dll)}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"  [Plugin] Ошибка загрузки {Path.GetFileName(dll)}: {ex.Message}");
            }
        }
    }
}

file sealed class PluginLoadContext : AssemblyLoadContext
{
    private readonly AssemblyDependencyResolver _resolver;

    internal PluginLoadContext(string pluginPath) : base(isCollectible: false)
    {
        _resolver = new AssemblyDependencyResolver(pluginPath);
    }

    protected override Assembly? Load(AssemblyName assemblyName)
    {
        string? path = _resolver.ResolveAssemblyToPath(assemblyName);
        return path != null ? LoadFromAssemblyPath(path) : null;
    }
}
