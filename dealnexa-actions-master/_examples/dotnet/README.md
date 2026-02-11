# .NET Workflows

A collection of reusable GitHub Actions and Workflows for automating CI/CD, releases, and other common tasks across the organization repositories specific for .NET projects.

## Template Values
- **[build-filter.slnf](build-filter.slnf)**: Change solution path and include all project paths for the actual projects you want to build as packages.
- **[Directory.Build.props](Director.Build.props)**: Change comment section for copyright year and the two references to your repository.
- **[Directory.Packages.props](Director.Packages.props)**: Remove sample packages to include in your release and add the necessary ones accordingly. This group entails all projects to be released, they cannot be separated by project.

## Solution/Project Changes
1. Add the following code in your `.slnx` file below the `<Project>` items:
    ```xml
    <Folder Name="/_solution.props/">
        <File Path="Directory.Build.props" />
        <File Path="Directory.Packages.props" />
    </Folder>
    ```
2. Create a `README.md` file inside each project folder for installation and usage instructions (not development).
3. Remove the `PropertyGroup` entry that specifies things like: framework version, implicit usings and other project configurations as now they are handled by `Directory.Build.props`.
4. Add the following entry in your `.csproj` file on each project:
    ```xml
    <PropertyGroup>
        <Title>[Package Tile]</Title>
        <PackageId>[Package.Id]</PackageId>
        <Description>[Package Description]</Description>
        <PackageReadmeFile>README.md</PackageReadmeFile>
        <PackageTags>[package;tags;you;want]</PackageTags>
    </PropertyGroup>

    <ItemGroup>
        <None Include="README.md" Pack="true" PackagePath="/" />
    </ItemGroup>
    ```
5. Change all your existing package references in your `.csproj` by removing the version number as the version will now be handled by `Directory.Packages.props`.