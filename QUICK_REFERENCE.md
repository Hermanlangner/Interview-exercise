# Quick Reference - Interview Exercises (AI Generated)

## 🚀 Getting Started Checklist
- [ ] Read the problem description and examples carefully
- [ ] Check the TODO comments for hints
- [ ] Uncomment the corresponding test as you implement each method
- [ ] Run tests frequently: `dotnet test --filter "MethodName"`

## 🔄 Recursion Quick Reference

### Base Pattern
```csharp
ReturnType RecursiveMethod(Parameters) {
    // 1. Base case - what stops the recursion?
    if (baseCondition)
        return baseValue;

    // 2. Recursive case - must progress toward base case
    return Combine(currentValue, RecursiveMethod(smallerProblem));
}
```

### Common Base Cases
- **Numbers**: `n == 0` or `n == 1` or `n < 10`
- **Strings**: `string.IsNullOrEmpty(str)` or `str.Length <= 1`
- **Arrays**: `index >= arr.Length` or `index == arr.Length - 1`
- **Collections**: `list.Count == 0`

### Essential C# Methods for Recursion
```csharp
// String operations
str.Substring(1)           // Get all except first char
str.Substring(0, len - 1)  // Get all except last char
str[0]                      // First character
str[str.Length - 1]         // Last character

// Number operations
n / 10                      // Remove last digit
n % 10                      // Get last digit
Math.Abs(n)                 // Handle negative numbers

// Array/List operations
arr[index]                  // Access element
new List<int>(current)      // Create copy of list
list.RemoveAt(list.Count-1) // Remove last element (for backtracking)
```

## 🌳 Trees Quick Reference

### Tree Node Structure
```csharp
public class TreeNode {
    public int Value { get; set; }
    public TreeNode Left { get; set; }
    public TreeNode Right { get; set; }
}
```

### Basic Tree Patterns

#### Pattern 1: Process All Nodes
```csharp
Result ProcessTree(TreeNode node) {
    if (node == null)
        return defaultValue;

    // Process current + recursively process children
    var leftResult = ProcessTree(node.Left);
    var rightResult = ProcessTree(node.Right);
    return Combine(node.Value, leftResult, rightResult);
}
```

#### Pattern 2: Search for Something
```csharp
bool SearchTree(TreeNode node, target) {
    if (node == null)
        return false;

    if (node.Value == target)
        return true;

    return SearchTree(node.Left, target) || SearchTree(node.Right, target);
}
```

#### Pattern 3: Level-Order with Queue
```csharp
var queue = new Queue<TreeNode>();
queue.Enqueue(root);

while (queue.Count > 0) {
    int levelSize = queue.Count;  // Important: capture level size

    for (int i = 0; i < levelSize; i++) {
        var node = queue.Dequeue();
        // Process node

        if (node.Left != null) queue.Enqueue(node.Left);
        if (node.Right != null) queue.Enqueue(node.Right);
    }
}
```

### Common Tree Checks
```csharp
// Is leaf node?
if (node.Left == null && node.Right == null)

// Has only one child?
if (node.Left == null && node.Right != null) // Only right
if (node.Left != null && node.Right == null) // Only left

// Height of tree
int Height(TreeNode node) {
    if (node == null) return 0;  // or -1 depending on definition
    return 1 + Math.Max(Height(node.Left), Height(node.Right));
}
```

## ⚠️ Common Gotchas

### Recursion Pitfalls
1. **Forgetting base case** → Stack overflow
2. **Not progressing toward base case** → Infinite recursion
3. **Modifying shared state** → Use new copies or backtrack
4. **Off-by-one errors** → Test with small inputs (0, 1, 2)
5. **Not handling negative numbers** → Use `Math.Abs()` when needed

### Tree Pitfalls
1. **Null checks** → Always check `if (node == null)`
2. **Leaf vs node with one child** → Different handling needed
3. **Level order size** → Capture `queue.Count` before loop
4. **Modifying tree during traversal** → Can cause issues
5. **BST assumption** → Not all trees are BSTs

## 🎯 Problem-Solving Tips

### Step 1: Understand
- What's the input? Output?
- What are the constraints?
- What about edge cases?

### Step 2: Plan
- Identify the pattern
- Choose recursive vs iterative
- Think about base case first

### Step 3: Implement
- Start simple, optimize later
- Test with minimal input
- Add complexity gradually

### Step 4: Debug
- Add print statements
- Trace through with small input
- Check your base cases

## 💡 Optimization Hints

### When to Use What
| Situation | Consider |
|-----------|----------|
| Repeated calculations | Memoization (Dictionary cache) |
| Deep recursion | Convert to iteration |
| Multiple passes | Combine into single pass |
| String building | Use StringBuilder |
| Path tracking | Pass list by reference, backtrack |

### Space vs Time
- **Recursion**: Uses O(depth) stack space
- **Iteration**: Usually O(1) space
- **Memoization**: Trades space for time
- **BFS**: Uses O(width) space
- **DFS**: Uses O(height) space

## 🔍 Testing Your Solution

### Quick Test Cases
```csharp
// Numbers
Test with: 0, 1, -1, large number, negative number

// Strings
Test with: "", "a", "ab", palindrome, all same chars

// Arrays
Test with: [], [1], [1,2], sorted, reverse sorted, duplicates

// Trees
Test with: null, single node, only left children, only right children, balanced tree
```

### Debug Output
```csharp
// Add debug prints (remove before submitting)
Console.WriteLine($"Current value: {value}");
Console.WriteLine($"Recursive call with: {parameter}");
Console.WriteLine($"Base case reached: {condition}");
```

## 📝 Final Checklist
- [ ] All TODOs implemented
- [ ] Tests uncommented and passing
- [ ] Edge cases handled
- [ ] No infinite recursion
- [ ] Clean, readable code
- [ ] Removed debug statements

## 🆘 Stuck?
1. Re-read the problem description
2. Check the hints in TODO comments
3. Look at similar problems in Example files
4. Start with the simplest test case
5. Draw out the recursion tree or actual tree
6. Think: "What would I do manually?"

Remember: The goal is to demonstrate problem-solving skills, not memorization!
