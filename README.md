# Interview-exercise

A comprehensive C# interview exercise focusing on Recursion and Tree data structures with examples, exercises, and tests.

## Pre-reading
- https://www.freecodecamp.org/news/how-recursion-works-explained-with-flowcharts-and-a-video-de61f40cb7f9/
- https://en.wikipedia.org/wiki/Tree_(abstract_data_type)
- https://www.geeksforgeeks.org/dsa/introduction-to-tree-data-structure/
- https://www.freecodecamp.org/news/all-you-need-to-know-about-tree-data-structures-bceacb85490c/

## Project Structure

```
Interview-exercise/
├── README.md
├── Recursion/
│   ├── RecursionExample.cs      # Fully implemented recursion examples
│   ├── RecursionExercise.cs     # Exercises for candidates to implement
│   └── RecursionTests.cs        # Unit tests for both examples and exercises
└── Trees/
    ├── TreeNode.cs               # Tree node data structures
    ├── TreeExample.cs            # Fully implemented tree algorithms
    ├── TreeExercise.cs           # Exercises for candidates to implement
    └── TreeTests.cs              # Unit tests for both examples and exercises
```

## Prerequisites

- .NET 8.0 SDK or later (download from https://dotnet.microsoft.com/download)
  - Note: The project currently targets .NET 9.0 but can be modified to work with .NET 6.0+ by updating the `TargetFramework` in the .csproj file
- A code editor (Visual Studio, VS Code, or Rider recommended)
- xUnit test framework (included via NuGet)

## Quick Start

If you already have .NET installed and just want to run the tests:

```bash
# Clone the repository
cd Interview-exercise

# Restore packages and build
dotnet restore
dotnet build

# Run all tests
dotnet test

# Run only the example tests (should all pass)
dotnet test --filter "FullyQualifiedName~RecursionExampleTests|TreeExampleTests"
```

## Setup Instructions

### 1. Clone or Download the Repository
```bash
git clone [repository-url]
cd Interview-exercise
```

### 2. Create a .NET Solution and Project
```bash
# Create a new solution
dotnet new sln -n InterviewExercise

# Create a new class library project
dotnet new classlib -n InterviewExercise -o .

# Add the project to the solution
dotnet sln add InterviewExercise.csproj

# Add xUnit test packages
dotnet add package xunit
dotnet add package xunit.runner.visualstudio
dotnet add package Microsoft.NET.Test.Sdk
```

### 3. Update the Project File (if needed)
The project file is already configured, but if you need to modify the target framework:
```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net9.0</TargetFramework>  <!-- Change this to net6.0, net7.0, net8.0, or net9.0 as needed -->
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <IsPackable>false</IsPackable>
    <GenerateDocumentationFile>true</GenerateDocumentationFile>
    <NoWarn>1591;CS8600;CS8601;CS8602;CS8603;CS8604;CS8618;CS8625</NoWarn>
    <RootNamespace>Interview</RootNamespace>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="Microsoft.NET.Test.Sdk" Version="17.8.0" />
    <PackageReference Include="xunit" Version="2.6.1" />
    <PackageReference Include="xunit.runner.visualstudio" Version="2.5.3">
      <IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
      <PrivateAssets>all</PrivateAssets>
    </PackageReference>
    <PackageReference Include="coverlet.collector" Version="6.0.0">
      <IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
      <PrivateAssets>all</PrivateAssets>
    </PackageReference>
  </ItemGroup>
</Project>
```

## Running the Tests

### Option 1: Command Line
```bash
# Run all tests
dotnet test

# Run tests with detailed output
dotnet test --logger "console;verbosity=detailed"

# Run specific test category (e.g., only Recursion tests)
dotnet test --filter "FullyQualifiedName~Interview.Recursion"

# Run specific test category (e.g., only Tree tests)
dotnet test --filter "FullyQualifiedName~Interview.Trees"

# Run with code coverage (requires coverlet package)
dotnet add package coverlet.msbuild
dotnet test /p:CollectCoverage=true
```

### Option 2: Visual Studio
1. Open the solution file (`InterviewExercise.sln`) in Visual Studio
2. Build the solution: `Build` → `Build Solution` (or press `Ctrl+Shift+B`)
3. Open Test Explorer: `Test` → `Test Explorer` (or press `Ctrl+E, T`)
4. Click "Run All Tests" in Test Explorer
5. View test results in the Test Explorer window

### Option 3: Visual Studio Code
1. Install the C# extension for VS Code
2. Open the project folder in VS Code
3. Open the integrated terminal (`View` → `Terminal`)
4. Run tests using the command line options above
5. Or use the .NET Core Test Explorer extension for a GUI

### Option 4: JetBrains Rider
1. Open the solution in Rider
2. Use the Unit Tests tool window
3. Click "Run All Tests" or right-click specific test files/methods

## How to Use This Repository

### For Candidates

#### 1. Study the Examples
- Review `RecursionExample.cs` for recursion patterns
- Review `TreeExample.cs` for tree algorithm implementations
- These contain fully working code with best practices

#### 2. Implement the Exercises
- Start with `RecursionExercise.cs` - implement all methods marked with `TODO`
- Move on to `TreeExercise.cs` - implement tree algorithms
- Methods are ordered by difficulty (basic → advanced → challenging)

#### 3. Test Your Solutions
- Uncomment the test code in the corresponding test files
- Run the tests to verify your implementations
- All tests should pass when correctly implemented

### For Interviewers

#### Selecting Exercises
- **15-30 minutes**: Pick 2-3 basic exercises
- **45-60 minutes**: Include 1-2 advanced exercises
- **Take-home**: Assign the full exercise set

#### Difficulty Levels

**Recursion Exercises:**
- Basic: CountDigits, SumOfDigits, FindMax
- Intermediate: GenerateBinaryStrings, IsSorted, RemoveCharacter
- Advanced: GetPermutations, ClimbingStairs
- Challenging: GetSubsets

**Tree Exercises:**
- Basic: CountLeaves, SumOfNodes, MinDepth
- Intermediate: InOrderIterative, ZigzagLevelOrder, IsHeightBalanced
- Advanced: PathsWithSum, FindDistance, FlattenTree
- Challenging: VerticalOrderTraversal, ConstructBSTFromPreorder, MaxPathSum

#### Evaluation Criteria
- Correctness of solution
- Understanding of recursion/tree concepts
- Code cleanliness and style
- Edge case handling
- Time and space complexity analysis

## Tips for Success

### Recursion Tips
1. Always identify the base case(s) first
2. Ensure the recursive case reduces the problem size
3. Consider using helper methods for cleaner interfaces
4. Think about memoization for optimization
5. Trace through small examples by hand

### Tree Tips
1. Consider both recursive and iterative approaches
2. Understand different traversal methods and when to use them
3. Draw out tree examples when solving problems
4. Pay attention to null checks and edge cases
5. Consider using additional data structures (queues, stacks, maps)

## Common Issues and Solutions

### Build Errors
- Ensure you're using .NET 8.0 or later: `dotnet --version`
- If you have a different .NET version, update the `<TargetFramework>` in `InterviewExercise.csproj`
- Restore packages: `dotnet restore`
- Clean and rebuild: `dotnet clean && dotnet build`

### Version Mismatch
If you see errors about .NET version mismatch:
1. Check your installed .NET version: `dotnet --version`
2. Edit `InterviewExercise.csproj` and change `<TargetFramework>net9.0</TargetFramework>` to match your version (e.g., `net6.0`, `net7.0`, or `net8.0`)
3. Run `dotnet restore` and then `dotnet build`

### Test Discovery Issues
- Ensure test methods are public and have `[Fact]` or `[Theory]` attributes
- Check that test classes are public
- Verify xUnit packages are installed

### Namespace Issues
- All files use the `Interview` namespace with subnamespaces
- Recursion files: `Interview.Recursion` and `Interview.Recursion.Tests`
- Tree files: `Interview.Trees` and `Interview.Trees.Tests`

## Additional Resources

### Recursion
- [Recursion in C# - Microsoft Docs](https://docs.microsoft.com/en-us/dotnet/csharp/programming-guide/classes-and-structs/methods#recursion)
- [Dynamic Programming and Memoization](https://www.geeksforgeeks.org/memoization-1d-2d-and-3d/)

### Trees
- [Binary Tree Visualization Tool](https://visualgo.net/en/bst)
- [Tree Traversal Animations](https://www.cs.usfca.edu/~galles/visualization/BST.html)

## Contributing
Feel free to add more exercises or improve existing ones. Ensure all new exercises include:
1. Clear problem description in XML documentation
2. Method signature with TODO comment
3. Corresponding unit tests (initially commented out)
4. Example input/output in comments

## License
This project is for educational purposes. Feel free to use it for interviews, learning, or teaching.