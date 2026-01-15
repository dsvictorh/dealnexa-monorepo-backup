using System.Collections.Specialized;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Resources;
using System.Runtime.InteropServices;
using System.Security;
using DealNexa.Net.Sdk.Basics.Sys;

namespace DealNexa.Net.Sdk.Basics.Assemblies;

/// <summary>
///     Represents a common information provider for an assembly.
/// </summary>
public class AssemblyInfo
{
    private string? _assemblyName;
    private Version? _assemblyVersion;

    /// <summary>
    ///     Initializes a new instance of the <see cref="AssemblyInfo" /> class.
    /// </summary>
    /// <param name="assemblyInstance">An <see cref="Assembly" /> object.</param>
    /// ///
    /// <exception cref="ArgumentNullException"></exception>
    public AssemblyInfo(Assembly assemblyInstance)
    {
        if (assemblyInstance == null)
            throw new ArgumentNullException(nameof(assemblyInstance), "Assembly cannot be null");

        Assembly = assemblyInstance;
    }

    /// <summary>
    ///     Gets the underlying <see cref="Assembly" /> being represented by this <see cref="AssemblyInfo" /> object.
    /// </summary>
    /// <value>The assembly.</value>
    public Assembly Assembly { get; }

    /// <summary>
    ///     Gets the simple, unencrypted name of the <see cref="Assembly" />.
    /// </summary>
    public string Name
    {
        get
        {
            // The call to the AssemblyName function uses reflection.
            // It has some performance cost everytime it is being called.
            // To avoid that to happen, we capture the value in a member variable during the first call.
            if (string.IsNullOrWhiteSpace(_assemblyName))
                if (Assembly?.FullName != null)
                {
                    var assemblyName = Assembly.GetName();
                    _assemblyName = assemblyName.Name;
                    _assemblyVersion = assemblyName.Version;
                }

            return _assemblyName ?? string.Empty;
        }
    }

    /// <summary>
    ///     Gets the major, minor, revision, and build numbers of the <see cref="Assembly" />.
    /// </summary>
    /// <value>The version.</value>
    public Version? Version
    {
        get
        {
            // The call to the AssemblyName function uses reflection.
            // It has some performance cost everytime it is being called.
            // To avoid that to happen, we capture the value in a member variable during the first call.
            if (_assemblyVersion != null)
                if (Assembly?.FullName != null)
                {
                    var assemblyName = Assembly.GetName();
                    _assemblyName = assemblyName.Name;
                    _assemblyVersion = assemblyName.Version;
                }

            return _assemblyVersion;
        }
    }

    /// <summary>
    ///     Gets the title information of the <see cref="Assembly" />.
    /// </summary>
    /// <value>The title.</value>
    public string Title =>
        Assembly.GetCustomAttribute<AssemblyTitleAttribute>()?.Title ?? string.Empty;

    /// <summary>
    ///     Gets the description information of the <see cref="Assembly" />.
    /// </summary>
    /// <value>The description.</value>
    public string Description =>
        Assembly.GetCustomAttribute<AssemblyDescriptionAttribute>()?.Description ?? string.Empty;

    /// <summary>
    ///     Gets the company name information of the <see cref="Assembly" />.
    /// </summary>
    /// <value>The company.</value>
    public string Company => Assembly.GetCustomAttribute<AssemblyCompanyAttribute>()?.Company ?? string.Empty;

    /// <summary>
    ///     Gets the product name information of the <see cref="Assembly" />.
    /// </summary>
    /// <value>The product.</value>
    public string Product => Assembly.GetCustomAttribute<AssemblyProductAttribute>()?.Product ?? string.Empty;

    /// <summary>
    ///     Gets the copyright information of the <see cref="Assembly" />.
    /// </summary>
    /// <value>The copyright.</value>
    public string Copyright => Assembly.GetCustomAttribute<AssemblyCopyrightAttribute>()?.Copyright ?? string.Empty;

    /// <summary>
    ///     Gets the trademark information of the <see cref="Assembly" />.
    /// </summary>
    /// <value>The trademark.</value>
    public string Trademark => Assembly.GetCustomAttribute<AssemblyTrademarkAttribute>()?.Trademark ?? string.Empty;

    /// <summary>
    ///     Gets the configuration information of the <see cref="Assembly" />.
    /// </summary>
    /// <value>The configuration.</value>
    public string Configuration => Assembly.GetCustomAttribute<AssemblyConfigurationAttribute>()?.Configuration ??
                                   string.Empty;

    /// <summary>
    ///     Gets a boolean value indicating if the <see cref="Assembly" /> has been built as delay-signed.
    /// </summary>
    /// <value><c>true</c> if [delay sign]; otherwise, <c>false</c>.</value>
    public bool DelaySign => Assembly.GetCustomAttribute<AssemblyDelaySignAttribute>()?.DelaySign ?? false;

    /// <summary>
    ///     Gets the version information of the <see cref="Assembly" />.
    /// </summary>
    /// <value>The informational version.</value>
    public string InformationalVersion =>
        Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion ?? string.Empty;

    /// <summary>
    ///     Gets the name of the file containing the key pair used to generate a strong name for the attributed
    ///     <see cref="Assembly" />.
    /// </summary>
    /// <value>The key file.</value>
    public string KeyFile => Assembly.GetCustomAttribute<AssemblyKeyFileAttribute>()?.KeyFile ?? string.Empty;

    /// <summary>
    ///     Gets the culture name of the <see cref="Assembly" />.
    /// </summary>
    /// <value>The name of the culture.</value>
    public string CultureName => Assembly.GetCustomAttribute<NeutralResourcesLanguageAttribute>()?.CultureName ??
                                 string.Empty;

    /// <summary>
    ///     Gets the assembly version used to instruct the System.Resources.ResourceManager to ask for a particular
    ///     version of a satellite assembly to simplify updates of the main assembly of an application.
    /// </summary>
    /// <value>The satellite contract version.</value>
    public string SatelliteContractVersion =>
        Assembly.GetCustomAttribute<SatelliteContractVersionAttribute>()?.Version ?? string.Empty;

    /// <summary>
    ///     Gets the string representing the assembly version used to indicate to a COM client that all classes
    ///     in the current version of the assembly are compatible with classes in an earlier version of the assembly.
    /// </summary>
    /// <value>The COM compatible version.</value>
    public string ComCompatibleVersion => new Version(
            Assembly.GetCustomAttribute<ComCompatibleVersionAttribute>()?.MajorVersion ?? 0,
            Assembly.GetCustomAttribute<ComCompatibleVersionAttribute>()?.MinorVersion ?? 0,
            Assembly.GetCustomAttribute<ComCompatibleVersionAttribute>()?.BuildNumber ?? 0,
            Assembly.GetCustomAttribute<ComCompatibleVersionAttribute>()?.RevisionNumber ?? 0)
        .ToString();

    /// <summary>
    ///     Gets a boolean value indicating if the <see cref="Assembly" /> is exposed to COM.
    /// </summary>
    /// <value><c>true</c> if [COM visible]; otherwise, <c>false</c>.</value>
    public bool ComVisible => Assembly.GetCustomAttribute<ComVisibleAttribute>()?.Value ?? false;

    /// <summary>
    ///     Gets the GUID that is used as an ID if the <see cref="Assembly" /> is exposed to COM.
    /// </summary>
    /// <value>The unique identifier.</value>
    public string Guid => Assembly.GetCustomAttribute<GuidAttribute>()?.Value ?? string.Empty;

    /// <summary>
    ///     Gets a boolean value indicating whether the <see cref="Assembly" /> is CLS-compliant.
    /// </summary>
    /// <value><c>true</c> if [CLS compliant]; otherwise, <c>false</c>.</value>
    public bool ClsCompliant => Assembly.GetCustomAttribute<CLSCompliantAttribute>()?.IsCompliant ?? false;

    /// <summary>
    ///     Gets the path or UNC location of the loaded file that contains the manifest.
    /// </summary>
    /// <value>The location.</value>
    public string Location => Assembly.Location;

    /// <summary>
    ///     Gets the display name of the <see cref="Assembly" />.
    /// </summary>
    /// <value>The full name.</value>
    public string FullName => Assembly.FullName ?? string.Empty;

    /// <summary>
    ///     Gets the string representing the version of the common language runtime (CLR) saved in the file
    ///     containing the manifest.
    /// </summary>
    /// <value>The image runtime version.</value>
    public string ImageRuntimeVersion => Assembly.ImageRuntimeVersion;

    /// <summary>
    ///     Gets the date and time when the <see cref="Assembly" /> was built.
    /// </summary>
    /// <value>The build date.</value>
    public DateTime BuildDate => File.GetLastWriteTime(Assembly.Location);

    /// <summary>
    ///     Gets the root namespace of the <see cref="Assembly" />.
    /// </summary>
    /// <value>The root namespace.</value>
    public string RootNamespace => Assembly.GetExportedTypes()[0].Namespace ?? string.Empty;

    #region [ Methods ]

    /// <summary>
    ///     Gets a collection of assembly attributes exposed by the assembly.
    /// </summary>
    /// <returns>A System.Specialized.KeyValueCollection of assembly attributes.</returns>
    public NameValueCollection GetAttributes()
    {
        var assemblyAttributes = new NameValueCollection();

        //Add some values that are not in AssemblyInfo.
        assemblyAttributes.Add("Full Name", FullName);
        assemblyAttributes.Add("Name", Name);
        assemblyAttributes.Add("Version", Version?.ToString());
        assemblyAttributes.Add("Image Runtime Version", ImageRuntimeVersion);
        assemblyAttributes.Add("Build Date", BuildDate.ToString(CultureInfo.InvariantCulture));
        assemblyAttributes.Add("Location", Location);

        //Add all attributes available from AssemblyInfo.
        assemblyAttributes.Add("Title", Title);
        assemblyAttributes.Add("Description", Description);
        assemblyAttributes.Add("Company", Company);
        assemblyAttributes.Add("Product", Product);
        assemblyAttributes.Add("Copyright", Copyright);
        assemblyAttributes.Add("Trademark", Trademark);
        assemblyAttributes.Add("Configuration", Configuration);
        assemblyAttributes.Add("Delay Sign", DelaySign.ToString());
        assemblyAttributes.Add("Informational Version", InformationalVersion);
        assemblyAttributes.Add("Key File", KeyFile);
        assemblyAttributes.Add("Culture Name", CultureName);
        assemblyAttributes.Add("Satellite Contract Version", SatelliteContractVersion);
        assemblyAttributes.Add("Com Compatible Version", ComCompatibleVersion);
        assemblyAttributes.Add("Com Visible", ComVisible.ToString());
        assemblyAttributes.Add("Guid", Guid);
        assemblyAttributes.Add("CLS Compliant", ClsCompliant.ToString());

        return assemblyAttributes;
    }

    /// <summary>
    ///     Gets the specified assembly attribute if it is exposed by the assembly.
    /// </summary>
    /// <param name="attributeType">Type of the attribute to get.</param>
    /// <returns>The requested assembly attribute if it exists; otherwise null.</returns>
    /// <remarks>This method always returns <c>null</c> under Mono deployments.</remarks>
    public CustomAttributeData? GetCustomAttribute(Type attributeType)
    {
#if MONO
            return null;
#else
        //Returns the requested assembly attribute.
        return
            Assembly.GetCustomAttributesData()
                .FirstOrDefault(assemblyAttribute => assemblyAttribute.Constructor.DeclaringType == attributeType);
#endif
    }

    /// <summary>
    ///     Gets the specified embedded resource from the assembly.
    /// </summary>
    /// <param name="resourceName">The full name (including the namespace) of the embedded resource to get.</param>
    /// <returns>The embedded resource.</returns>
    public Stream? GetEmbeddedResource(string resourceName)
    {
        //Extracts and returns the requested embedded resource.
        return Assembly.GetEmbeddedResource(resourceName);
    }

    #endregion

    #region [ Static ]

    // Static Fields
    /// <summary>
    ///     The calling assembly
    /// </summary>
    private static AssemblyInfo? _callingAssembly;

    /// <summary>
    ///     The entry assembly
    /// </summary>
    private static AssemblyInfo? _entryAssembly;

    /// <summary>
    ///     The executing assembly
    /// </summary>
    private static AssemblyInfo? _executingAssembly;

    /// <summary>
    ///     The assembly cache
    /// </summary>
    private static Dictionary<string, Assembly>? _assemblyCache;

    /// <summary>
    ///     The added resolver
    /// </summary>
    private static bool _addedResolver;

    // Static Properties
    /// <summary>
    ///     Gets the <see cref="AssemblyInfo" /> object of the assembly that invoked the currently executing method.
    /// </summary>
    /// <value>The calling assembly.</value>
    public static AssemblyInfo CallingAssembly
    {
        get
        {
            if (_callingAssembly != null) return _callingAssembly;

            // We have to find the calling assembly of the caller.
            var trace = new StackTrace();
            var caller = Assembly.GetCallingAssembly();
            var current = Assembly.GetExecutingAssembly();

            var stackFrames = trace.GetFrames();

            foreach (var frame in stackFrames)
            {
                var method = frame.GetMethod();

                if ((object?)method != null && (object?)method.DeclaringType != null)
                {
                    var assembly = Assembly.GetAssembly(method.DeclaringType);

                    if (assembly != null && assembly != caller && assembly != current)
                    {
                        // Assembly is neither the current assembly or the calling assembly.
                        _callingAssembly = new AssemblyInfo(assembly);
                        break;
                    }
                }
            }

            return _callingAssembly ?? throw new InvalidOperationException();
        }
    }

    /// <summary>
    ///     Gets the <see cref="AssemblyInfo" /> object of the process executable in the default application domain.
    /// </summary>
    /// <value>The entry assembly.</value>
    public static AssemblyInfo EntryAssembly
    {
        get
        {
            if (_entryAssembly == null)
            {
                var entryAssembly = Assembly.GetEntryAssembly();
                if ((object?)entryAssembly == null)
                    entryAssembly =
                        Assembly.LoadFrom(
                            Process.GetCurrentProcess().MainModule?.FileName!);

                _entryAssembly = new AssemblyInfo(entryAssembly);
            }

            return _entryAssembly;
        }
    }

    /// <summary>
    ///     Gets the <see cref="AssemblyInfo" /> object of the assembly that contains the code that is currently
    ///     executing.
    /// </summary>
    /// <value>The executing assembly.</value>
    public static AssemblyInfo ExecutingAssembly
    {
        get
        {
            if (_executingAssembly == null)
                // Caller's assembly will be the executing assembly for the caller.
                _executingAssembly = new AssemblyInfo(Assembly.GetCallingAssembly());

            return _executingAssembly;
        }
    }

    // Static Methods

    /// <summary>
    ///     Loads the specified assembly that is embedded as a resource in the assembly.
    /// </summary>
    /// <param name="assemblyName">Name of the assembly to load.</param>
    /// <remarks>This cannot be used to load GSF.Core itself.</remarks>
    [SecurityCritical]
    public static void LoadAssemblyFromResource(string assemblyName)
    {
        // Hooks into assembly resolve event for current domain so it can load assembly from embedded resource.
        if (!_addedResolver)
        {
            AppDomain.CurrentDomain.AssemblyResolve += ResolveAssemblyFromResource;
            _addedResolver = true;
        }

        // Loads the assembly (This will invoke event that will resolve assembly from resource)
        AppDomain.CurrentDomain.Load(assemblyName);
    }

    /// <summary>
    ///     Resolves the assembly from resource.
    /// </summary>
    /// <param name="sender">The sender.</param>
    /// <param name="e">The <see cref="ResolveEventArgs" /> instance containing the event data.</param>
    /// <returns>Assembly.</returns>
    private static Assembly? ResolveAssemblyFromResource(object? sender, ResolveEventArgs e)
    {
        var shortName = e.Name.Split(',')[0];

        if (_assemblyCache == null) _assemblyCache = new Dictionary<string, Assembly>();

        var resourceAssembly = _assemblyCache[shortName];

        if ((object)resourceAssembly != null) return resourceAssembly;

        // Loops through all of the resources in the executing assembly.
        foreach (var name in Assembly.GetEntryAssembly()?.GetManifestResourceNames()!)
            // Sees if the embedded resource name matches the assembly it is trying to load.
            if (
                string.Compare(FilePathUtils.GetFileNameWithoutExtension(name),
                    EntryAssembly.RootNamespace + "." + shortName, StringComparison.OrdinalIgnoreCase) == 0)
            {
                // If so, loads embedded resource assembly into a binary buffer.
                var resourceStream =
                    Assembly.GetEntryAssembly()?.GetManifestResourceStream(name);

                if (resourceStream != null)
                {
                    var buffer = new byte[resourceStream.Length];
                    // ReSharper disable once MustUseReturnValue
                    resourceStream.ReadExactly(buffer, 0, (int)resourceStream.Length);
                    resourceStream.Close();

                    // Loads assembly from binary buffer.
                    resourceAssembly = Assembly.Load(buffer);

                    // Add assembly to the cache
                    _assemblyCache.Add(shortName, resourceAssembly);
                }

                break;
            }

        return resourceAssembly;
    }

    #endregion
}
