using System.Collections.Specialized;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Xml;

// IMPORTANT:
// For giving this assembly a strong name manually (signing)
// More info: http://www.codeguru.com/csharp/.net/net_general/article.php/c4643/Giving-a-NET-Assembly-a-Strong-Name.htm
//[assembly: AssemblyDelaySign(false)]
//[assembly: AssemblyKeyFile("udscodesignpublicprivatekeyfile.snk")]

namespace DealNexa.Net.Sdk.Basics.Assemblies;

/// <summary>
///     Defines extension functions related to Assemblies.
/// </summary>
public static class AssemblyUtils
{
    /// <summary>
    ///     Gets a list of <see cref="PackageInfo" /> objects as referenced packages from the given assembly.
    /// </summary>
    /// <param name="assembly"><see cref="Assembly" /> object to serch for referenced packages.</param>
    /// <returns>A list of <see cref="PackageInfo" /></returns>
    /// <exception cref="ArgumentNullException"></exception>
    public static IEnumerable<PackageInfo> GetPackagesLoadedByAssembly(this Assembly assembly)
    {
        if (assembly == null) throw new ArgumentNullException(nameof(assembly), "Assembly cannot be null");

        var result = new List<PackageInfo>();
        var packagesAssemblies = assembly.GetReferencedAssemblies().ToList();
        foreach (var package in packagesAssemblies)
            result.Add(new PackageInfo { PackageName = package.Name!, Version = package.Version?.ToString()! });

        return result;
    }

    /// <summary>
    ///     Returns only assembly name and version from full assembly name.
    /// </summary>
    /// <param name="assemblyInstance">An <see cref="Assembly" /> to get the short name of.</param>
    /// <returns>The assembly name and version from the full assembly name.</returns>
    public static string ShortName(this Assembly assemblyInstance)
    {
        return assemblyInstance.FullName?.Split(',')[0] ?? string.Empty;
    }

    /// <summary>
    ///     Gets the title information of the assembly.
    /// </summary>
    /// <param name="assemblyInstance">Source assembly.</param>
    /// <returns>The title information of the assembly.</returns>
    public static string Title(this Assembly assemblyInstance)
    {
        return new AssemblyInfo(assemblyInstance).Title;
    }

    /// <summary>
    ///     Gets the description information of the assembly.
    /// </summary>
    /// <param name="assemblyInstance">Source assembly.</param>
    /// <returns>The description information of the assembly.</returns>
    public static string Description(this Assembly assemblyInstance)
    {
        return new AssemblyInfo(assemblyInstance).Description;
    }

    /// <summary>
    ///     Gets the company name information of the assembly.
    /// </summary>
    /// <param name="assemblyInstance">Source assembly.</param>
    /// <returns>The company name information of the assembly.</returns>
    public static string Company(this Assembly assemblyInstance)
    {
        return new AssemblyInfo(assemblyInstance).Company;
    }

    /// <summary>
    ///     Gets the product name information of the assembly.
    /// </summary>
    /// <param name="assemblyInstance">Source assembly.</param>
    /// <returns>The product name information of the assembly.</returns>
    public static string Product(this Assembly assemblyInstance)
    {
        return new AssemblyInfo(assemblyInstance).Product;
    }

    /// <summary>
    ///     Gets the copyright information of the assembly.
    /// </summary>
    /// <param name="assemblyInstance">Source assembly.</param>
    /// <returns>The copyright information of the assembly.</returns>
    public static string Copyright(this Assembly assemblyInstance)
    {
        return new AssemblyInfo(assemblyInstance).Copyright;
    }

    /// <summary>
    ///     Gets the trademark information of the assembly.
    /// </summary>
    /// <param name="assemblyInstance">Source assembly.</param>
    /// <returns>The trademark information of the assembly.</returns>
    public static string Trademark(this Assembly assemblyInstance)
    {
        return new AssemblyInfo(assemblyInstance).Trademark;
    }

    /// <summary>
    ///     Gets the configuration information of the assembly.
    /// </summary>
    /// <param name="assemblyInstance">Source assembly.</param>
    /// <returns>The configuration information of the assembly.</returns>
    public static string Configuration(this Assembly assemblyInstance)
    {
        return new AssemblyInfo(assemblyInstance).Configuration;
    }

    /// <summary>
    ///     Gets a boolean value indicating if the assembly has been built as delay-signed.
    /// </summary>
    /// <param name="assemblyInstance">Source assembly.</param>
    /// <returns>True, if the assembly has been built as delay-signed; otherwise, False.</returns>
    public static bool DelaySign(this Assembly assemblyInstance)
    {
        return new AssemblyInfo(assemblyInstance).DelaySign;
    }

    /// <summary>
    ///     Gets the version information of the assembly.
    /// </summary>
    /// <param name="assemblyInstance">Source assembly.</param>
    /// <returns>The version information of the assembly</returns>
    public static string InformationalVersion(this Assembly assemblyInstance)
    {
        return new AssemblyInfo(assemblyInstance).InformationalVersion;
    }

    /// <summary>
    ///     Gets the name of the file containing the key pair used to generate a strong name for the attributed assembly.
    /// </summary>
    /// <param name="assemblyInstance">Source assembly.</param>
    /// <returns>A string containing the name of the file that contains the key pair.</returns>
    public static string KeyFile(this Assembly assemblyInstance)
    {
        return new AssemblyInfo(assemblyInstance).KeyFile;
    }

    /// <summary>
    ///     Gets the culture name of the assembly.
    /// </summary>
    /// <param name="assemblyInstance">Source assembly.</param>
    /// <returns>The culture name of the assembly.</returns>
    public static string CultureName(this Assembly assemblyInstance)
    {
        return new AssemblyInfo(assemblyInstance).CultureName;
    }

    /// <summary>
    ///     Gets the assembly version used to instruct the System.Resources.ResourceManager to ask for a particular
    ///     version of a satellite assembly to simplify updates of the main assembly of an application.
    /// </summary>
    /// <param name="assemblyInstance">Source assembly.</param>
    /// <returns>The satellite contract version of the assembly.</returns>
    public static string SatelliteContractVersion(this Assembly assemblyInstance)
    {
        return new AssemblyInfo(assemblyInstance).SatelliteContractVersion;
    }

    /// <summary>
    ///     Gets the string representing the assembly version used to indicate to a COM client that all classes
    ///     in the current version of the assembly are compatible with classes in an earlier version of the assembly.
    /// </summary>
    /// <param name="assemblyInstance">Source assembly.</param>
    /// <returns>
    ///     The string representing the assembly version in MajorVersion.MinorVersion.RevisionNumber.BuildNumber
    ///     format.
    /// </returns>
    public static string ComCompatibleVersion(this Assembly assemblyInstance)
    {
        return new AssemblyInfo(assemblyInstance).ComCompatibleVersion;
    }

    /// <summary>
    ///     Gets a boolean value indicating if the assembly is exposed to COM.
    /// </summary>
    /// <param name="assemblyInstance">Source assembly.</param>
    /// <returns>True, if the assembly is exposed to COM; otherwise, False.</returns>
    public static bool ComVisible(this Assembly assemblyInstance)
    {
        return new AssemblyInfo(assemblyInstance).ComVisible;
    }

    /// <summary>
    ///     Gets the assembly GUID that is used as an ID if the assembly is exposed to COM.
    /// </summary>
    /// <param name="assemblyInstance">Source assembly.</param>
    /// <returns>The assembly GUID that is used as an ID if the assembly is exposed to COM.</returns>
    public static string Guid(this Assembly assemblyInstance)
    {
        return new AssemblyInfo(assemblyInstance).Guid;
    }

    /// <summary>
    ///     Gets a boolean value indicating whether the indicated program element is CLS-compliant.
    /// </summary>
    /// <param name="assemblyInstance">Source assembly.</param>
    /// <returns>True, if the program element is CLS-compliant; otherwise, False.</returns>
    public static bool ClsCompliant(this Assembly assemblyInstance)
    {
        return new AssemblyInfo(assemblyInstance).ClsCompliant;
    }

    /// <summary>
    ///     Gets the date and time when the assembly was last built.
    /// </summary>
    /// <param name="assemblyInstance">Source assembly.</param>
    /// <returns>The date and time when the assembly was last built.</returns>
    public static DateTime BuildDate(this Assembly assemblyInstance)
    {
        return new AssemblyInfo(assemblyInstance).BuildDate;
    }

    /// <summary>
    ///     Gets the root namespace of the assembly.
    /// </summary>
    /// <param name="assemblyInstance">Source assembly.</param>
    /// <returns>The root namespace of the assembly.</returns>
    public static string RootNamespace(this Assembly assemblyInstance)
    {
        return new AssemblyInfo(assemblyInstance).RootNamespace;
    }

    /// <summary>
    ///     Gets a name/value collection of assembly attributes exposed by the assembly.
    /// </summary>
    /// <param name="assemblyInstance">Source assembly.</param>
    /// <returns>A NameValueCollection of assembly attributes.</returns>
    public static NameValueCollection GetAttributes(this Assembly assemblyInstance)
    {
        return new AssemblyInfo(assemblyInstance).GetAttributes();
    }

    /// <summary>
    ///     Recursively attempts to load all assemblies referenced from the given assembly.
    /// </summary>
    /// <param name="assemblyInstance">The assembly whose references are to be loaded.</param>
    /// <returns>True if the references were successfully loaded; false otherwise.</returns>
    /// <remarks>
    ///     If an object is created from a type that is loaded from an assembly, and if that
    ///     assembly's references fail to load during instantiation, an exception may be thrown
    ///     from both the constructor and the finalizer of the object that was instantiated.
    ///     This method allows us to ensure that all referenced assemblies can be loaded
    ///     before attempting to instantiate a type from that assembly.
    /// </remarks>
    public static bool TryLoadAllReferences(this Assembly assemblyInstance)
    {
        return TryLoadAllReferences(assemblyInstance,
            new HashSet<string>(
                AppDomain.CurrentDomain.GetAssemblies().Select(assembly => assembly.GetName().ToString())));
    }

    // Recursively attempts to load all assemblies referenced from the given assembly.
    /// <summary>
    ///     Tries the load all references.
    /// </summary>
    /// <param name="assembly">The assembly.</param>
    /// <param name="validNames">The valid names.</param>
    /// <returns><c>true</c> if XXXX, <c>false</c> otherwise.</returns>
    private static bool TryLoadAllReferences(Assembly assembly, ISet<string> validNames)
    {
        try
        {
            // Base case: all referenced assemblies' names are present in the set of valid names
            var referencedAssemblyNames = assembly.GetReferencedAssemblies()
                .Where(referencedAssemblyName => !validNames.Contains(referencedAssemblyName.ToString()));

            // Load each referenced assembly and recursively load their references as well
            foreach (var referencedAssemblyName in referencedAssemblyNames)
            {
                var referencedAssembly = Assembly.Load(referencedAssemblyName);
                validNames.Add(referencedAssemblyName.ToString());

                if (!TryLoadAllReferences(referencedAssembly, validNames)) return false;
            }

            // All referenced assemblies loaded successfully
            return true;
        }
        catch
        {
            // Error loading a referenced assembly
            return false;
        }
    }

    /* Legacy methods */

    /// <summary>
    ///     Gets the specified embedded resource file from the assembly.
    /// </summary>
    /// <param name="assemblyName">The namespace of you assembly.</param>
    /// <param name="resourceName">The name of the file to extract.</param>
    /// <param name="isExternalAssembly">True if the resource is external to the assembly</param>
    /// <returns>A stream containing the file data.</returns>
    /// <exception cref="Exception">
    ///     Could not locate embedded resource ' + resourceName + ' in assembly ' +
    ///     assemblyName +
    ///     '
    /// </exception>
    public static Stream? GetEmbeddedResource(string assemblyName, string resourceName,
        bool isExternalAssembly = false)
    {
        Stream? stream;
        try
        {
            Assembly assembly;
            if (isExternalAssembly)
            {
                assembly = Assembly.LoadFile(assemblyName);
                stream = assembly.GetManifestResourceStream(resourceName);
            }
            else
            {
                assembly = Assembly.Load(assemblyName);
                stream = assembly.GetManifestResourceStream(assemblyName + "." + resourceName);
            }
        }
        catch (Exception e)
        {
            throw new Exception(assemblyName + ": " + e.Message);
        }

        if (stream == null)
            throw new Exception("Could not locate embedded resource '" + resourceName + "' in assembly '" +
                                assemblyName +
                                "'");

        return stream;
    }

    /// <summary>
    ///     Gets the specified embedded resource from the assembly.
    /// </summary>
    /// <param name="assemblyInstance">Source assembly.</param>
    /// <param name="resourceName">The full name (including the namespace) of the embedded resource to get.</param>
    /// <param name="isExternalAssembly">if set to <c>true</c> [is external assembly].</param>
    /// <returns>The embedded resource.</returns>
    public static Stream? GetEmbeddedResource(this Assembly assemblyInstance,
        string resourceName,
        bool isExternalAssembly = false)
    {
        if (isExternalAssembly)
            //Extracts and returns the requested embedded resource.
            return assemblyInstance.GetManifestResourceStream(resourceName);

        var assemblyName = assemblyInstance.GetName().Name;
        //Extracts and returns the requested embedded resource.
        return assemblyInstance.GetManifestResourceStream(assemblyName + "." + resourceName);
    }

    /// <summary>
    ///     Extracts an embedded XML file out of a given assembly.
    /// </summary>
    /// <param name="assemblyName">Name of the assembly.</param>
    /// <param name="resourceName">The name of the file to extract.</param>
    /// <param name="isExternalAssembly">True if the resource is external to the assembly</param>
    /// <returns>A stream containing the file data.</returns>
    public static XmlDocument GetEmbeddedXml(string assemblyName, string resourceName,
        bool isExternalAssembly = false)
    {
        var stream = GetEmbeddedResource(assemblyName, resourceName, isExternalAssembly);
        var tr = new XmlTextReader(stream ?? throw new InvalidOperationException());
        var xml = new XmlDocument();
        xml.Load(tr);
        return xml;
    }

    /// <summary>
    ///     Extracts an embedded XML file out of a given assembly.
    /// </summary>
    /// <param name="assemblyInstance">The assembly object.</param>
    /// <param name="resourceName">The name of the file to extract.</param>
    /// <param name="isExternalAssembly">if set to <c>true</c> [is external assembly].</param>
    /// <returns>A stream containing the file data.</returns>
    public static XmlDocument? GetEmbeddedXml(Assembly assemblyInstance, string resourceName,
        bool isExternalAssembly)
    {
        var stream = GetEmbeddedResource(assemblyInstance, resourceName, isExternalAssembly);
        if (stream != null)
        {
            var tr = new XmlTextReader(stream);
            var xml = new XmlDocument();
            xml.Load(tr);
            return xml;
        }

        return null;
    }

    /// <summary>
    ///     Extracts the assembly properties.
    /// </summary>
    /// <param name="assemblyName">Name of the assembly.</param>
    /// <param name="isExternalAssembly">if set to <c>true</c> [is external assembly].</param>
    /// <returns>Key/Value map of assembly properties.</returns>
    /// <exception cref="Exception"></exception>
    /// <exception cref="Exception"></exception>
    public static Dictionary<string, string> GetAssemblyAttributes(string assemblyName,
        bool isExternalAssembly = false)
    {
        try
        {
            Assembly assembly;
            if (isExternalAssembly)
                assembly = Assembly.LoadFile(assemblyName);
            else
                assembly = Assembly.Load(assemblyName);

            return GetAssemblyAttributes(assembly);
        }
        catch (Exception e)
        {
            throw new Exception(assemblyName + ": " + e.Message);
        }
    }

    /// <summary>
    ///     Extracts the assembly properties.
    /// </summary>
    /// <param name="assemblyInstance">The assembly object.</param>
    /// <returns>Key/Value map of assembly properties.</returns>
    /// <exception cref="ArgumentNullException"></exception>
    /// <exception cref="Exception"></exception>
    /// <exception cref="ArgumentNullException"></exception>
    /// <exception cref="Exception"></exception>
    public static Dictionary<string, string> GetAssemblyAttributes(Assembly assemblyInstance)
    {
        if (assemblyInstance == null) throw new ArgumentNullException(nameof(assemblyInstance));

        try
        {
            var result = new Dictionary<string, string>();
            var customAttributes = assemblyInstance.GetCustomAttributes(true);

            if (customAttributes.Length <= 0) return result;

            foreach (var t in customAttributes)
                if (t.GetType().Name.Contains("AssemblyTitle"))
                    result.Add("Title", ((AssemblyTitleAttribute)t).Title);
                else if (t.GetType().Name.Contains("AssemblyDescription"))
                    result.Add("Description", ((AssemblyDescriptionAttribute)t).Description);
                else if (t.GetType().Name.Contains("AssemblyCompany"))
                    result.Add("Company", ((AssemblyCompanyAttribute)t).Company);
                else if (t.GetType().Name.Contains("AssemblyProduct"))
                    result.Add("Product", ((AssemblyProductAttribute)t).Product);
                else if (t.GetType().Name.Contains("AssemblyCopyright"))
                    result.Add("Copyright", ((AssemblyCopyrightAttribute)t).Copyright);
                else if (t.GetType().Name.Contains("AssemblyFileVersion"))
                    result.Add("Version", ((AssemblyFileVersionAttribute)t).Version);
                else if (t.GetType().Name.Contains("AssemblyConfiguration"))
                    result.Add("Configuration",
                        ((AssemblyConfigurationAttribute)t).Configuration);
                else if (t.GetType().Name.Contains("Guid")) result.Add("Guid", ((GuidAttribute)t).Value);

            return result;
        }
        catch (Exception e)
        {
            throw new Exception(assemblyInstance.GetName().FullName + ": " + e.Message);
        }
    }
}
