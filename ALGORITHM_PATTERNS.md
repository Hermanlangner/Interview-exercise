# Algorithm Patterns Reference (AI Generated but look mostly correct)

## Recursion Patterns

### 1. Linear Recursion
**Pattern**: Single recursive call per function invocation
**When to use**: Processing sequences, simple reductions
```csharp
// Example: Sum of array
int Sum(int[] arr, int index) {
    if (index >= arr.Length) return 0;  // Base case
    return arr[index] + Sum(arr, index + 1);  // Linear recursive call
}
```

### 2. Binary Recursion
**Pattern**: Two recursive calls per function invocation
**When to use**: Tree traversal, divide-and-conquer
```csharp
// Example: Fibonacci
int Fib(int n) {
    if (n <= 1) return n;  // Base case
    return Fib(n-1) + Fib(n-2);  // Two recursive calls
}
```

### 3. Tail Recursion
**Pattern**: Recursive call is the last operation
**When to use**: Can be optimized to iteration
```csharp
// Example: Factorial with accumulator
int Factorial(int n, int acc = 1) {
    if (n <= 1) return acc;
    return Factorial(n - 1, n * acc);  // Tail recursive
}
```

### 4. Backtracking Pattern
**Pattern**: Build solution incrementally, undo if invalid
**When to use**: Permutations, combinations, path finding
```csharp
void Backtrack(State state, List<Solution> results) {
    if (IsComplete(state)) {
        results.Add(Copy(state));
        return;
    }

    foreach (var choice in GetChoices(state)) {
        MakeChoice(state, choice);
        Backtrack(state, results);
        UndoChoice(state, choice);  // Backtrack
    }
}
```

### 5. Divide and Conquer
**Pattern**: Split problem, solve recursively, combine results
**When to use**: Sorting, searching, optimization
```csharp
Result DivideAndConquer(Problem problem) {
    if (IsBaseCase(problem))
        return SolveDirectly(problem);

    var subproblems = Divide(problem);
    var subresults = subproblems.Select(DivideAndConquer);
    return Combine(subresults);
}
```

### 6. Memoization Pattern
**Pattern**: Cache results of expensive recursive calls
**When to use**: Overlapping subproblems (DP)
```csharp
Dictionary<Key, Result> memo = new Dictionary<Key, Result>();

Result Solve(Input input) {
    var key = GetKey(input);
    if (memo.ContainsKey(key))
        return memo[key];

    // Base case check
    if (IsBaseCase(input))
        return BaseResult(input);

    // Compute and store
    var result = ComputeRecursively(input);
    memo[key] = result;
    return result;
}
```

## Tree Patterns

### 1. Tree Traversal Pattern
**Pattern**: Visit all nodes in specific order
```csharp
// In-order (Left-Root-Right)
void InOrder(TreeNode node) {
    if (node == null) return;
    InOrder(node.Left);
    Process(node.Value);
    InOrder(node.Right);
}

// Pre-order (Root-Left-Right)
void PreOrder(TreeNode node) {
    if (node == null) return;
    Process(node.Value);
    PreOrder(node.Left);
    PreOrder(node.Right);
}

// Post-order (Left-Right-Root)
void PostOrder(TreeNode node) {
    if (node == null) return;
    PostOrder(node.Left);
    PostOrder(node.Right);
    Process(node.Value);
}
```

### 2. Level-Order Traversal (BFS)
**Pattern**: Process tree level by level using queue
```csharp
List<List<int>> LevelOrder(TreeNode root) {
    var result = new List<List<int>>();
    if (root == null) return result;

    var queue = new Queue<TreeNode>();
    queue.Enqueue(root);

    while (queue.Count > 0) {
        int levelSize = queue.Count;
        var currentLevel = new List<int>();

        for (int i = 0; i < levelSize; i++) {
            var node = queue.Dequeue();
            currentLevel.Add(node.Value);

            if (node.Left != null) queue.Enqueue(node.Left);
            if (node.Right != null) queue.Enqueue(node.Right);
        }

        result.Add(currentLevel);
    }
    return result;
}
```

### 3. Top-Down Tree Recursion
**Pattern**: Pass information from parent to children
```csharp
void TopDown(TreeNode node, ParentInfo info) {
    if (node == null) return;

    // Process current node with parent info
    Process(node, info);

    // Pass updated info to children
    var childInfo = UpdateInfo(info, node);
    TopDown(node.Left, childInfo);
    TopDown(node.Right, childInfo);
}
```

### 4. Bottom-Up Tree Recursion
**Pattern**: Collect information from children to parent
```csharp
Result BottomUp(TreeNode node) {
    if (node == null)
        return DefaultResult();

    // Get results from children
    var leftResult = BottomUp(node.Left);
    var rightResult = BottomUp(node.Right);

    // Combine with current node
    return Combine(node.Value, leftResult, rightResult);
}
```

### 5. Path Finding Pattern
**Pattern**: Track path while traversing, backtrack when needed
```csharp
void FindPaths(TreeNode node, List<int> currentPath, List<List<int>> results) {
    if (node == null) return;

    // Add current node to path
    currentPath.Add(node.Value);

    // Check if this is a valid end point
    if (IsTargetNode(node)) {
        results.Add(new List<int>(currentPath));
    }

    // Explore children
    FindPaths(node.Left, currentPath, results);
    FindPaths(node.Right, currentPath, results);

    // Backtrack
    currentPath.RemoveAt(currentPath.Count - 1);
}
```

### 6. Tree Construction Pattern
**Pattern**: Build tree from traversal arrays or other data
```csharp
TreeNode BuildTree(int[] data, ref int index) {
    // Base case check
    if (index >= data.Length || data[index] == NULL_MARKER)
        return null;

    // Create node
    var node = new TreeNode(data[index]);
    index++;

    // Recursively build subtrees
    node.Left = BuildTree(data, ref index);
    node.Right = BuildTree(data, ref index);

    return node;
}
```

### 7. BST-Specific Patterns
**Pattern**: Leverage BST property for efficiency
```csharp
// Search in BST - O(log n) if balanced
TreeNode SearchBST(TreeNode root, int val) {
    if (root == null || root.Value == val)
        return root;

    if (val < root.Value)
        return SearchBST(root.Left, val);
    else
        return SearchBST(root.Right, val);
}

// Insert into BST
TreeNode InsertBST(TreeNode root, int val) {
    if (root == null)
        return new TreeNode(val);

    if (val < root.Value)
        root.Left = InsertBST(root.Left, val);
    else
        root.Right = InsertBST(root.Right, val);

    return root;
}
```

## Common Techniques

### 1. Multiple Return Values
When you need to return multiple pieces of information:
```csharp
// Using tuples
(int height, bool isBalanced) CheckBalance(TreeNode node) {
    if (node == null) return (0, true);

    var (leftH, leftBal) = CheckBalance(node.Left);
    if (!leftBal) return (-1, false);

    var (rightH, rightBal) = CheckBalance(node.Right);
    if (!rightBal) return (-1, false);

    bool balanced = Math.Abs(leftH - rightH) <= 1;
    return (Math.Max(leftH, rightH) + 1, balanced);
}
```

### 2. Using Helper Methods
Keep public interface clean:
```csharp
public bool IsPalindrome(string s) {
    return IsPalindromeHelper(s, 0, s.Length - 1);
}

private bool IsPalindromeHelper(string s, int left, int right) {
    if (left >= right) return true;
    if (s[left] != s[right]) return false;
    return IsPalindromeHelper(s, left + 1, right - 1);
}
```

### 3. Passing by Reference
When you need to maintain state across recursive calls:
```csharp
void CountNodes(TreeNode node, ref int count) {
    if (node == null) return;
    count++;
    CountNodes(node.Left, ref count);
    CountNodes(node.Right, ref count);
}
```

### 4. Using Index Instead of Substring
More efficient for string processing:
```csharp
bool IsPalindrome(string s, int start, int end) {
    if (start >= end) return true;
    if (s[start] != s[end]) return false;
    return IsPalindrome(s, start + 1, end - 1);
}
// Instead of: IsPalindrome(s.Substring(1, s.Length - 2))
```

## Problem-Solving Checklist

### Before Starting
- [ ] Understand the problem completely
- [ ] Clarify edge cases (null, empty, single element)
- [ ] Identify the pattern (which template applies?)
- [ ] Work through a simple example by hand

### During Implementation
- [ ] Start with base case(s)
- [ ] Ensure recursion progresses toward base case
- [ ] Handle null/empty inputs
- [ ] Consider using helper methods for cleaner code
- [ ] Think about optimization (memoization, early termination)

### After Implementation
- [ ] Test with edge cases
- [ ] Verify no infinite recursion
- [ ] Check time/space complexity
- [ ] Consider iterative alternative if stack overflow risk

## Time & Space Complexity Cheat Sheet

### Recursion
- **Linear recursion**: O(n) time, O(n) stack space
- **Binary recursion**: O(2^n) time without memoization
- **With memoization**: Often reduces to O(n) or O(n²)
- **Tail recursion**: Can be O(1) space if optimized

### Trees
- **Traversal**: O(n) time, O(h) space (h = height)
- **Balanced tree operations**: O(log n) time
- **Unbalanced tree operations**: O(n) worst case
- **Level-order**: O(n) time, O(w) space (w = max width)
- **Path finding**: O(n) time, O(h) space for path storage

## Quick Reference: When to Use What

| Problem Type | Recommended Pattern |
|-------------|-------------------|
| Count/Sum all elements | Linear recursion or tree traversal |
| Find max/min | Bottom-up recursion |
| Generate combinations | Backtracking |
| Path finding | DFS with backtracking |
| Level-wise processing | BFS (level-order) |
| Tree construction | Divide and conquer |
| Optimization problems | Dynamic programming with memoization |
| Search in BST | BST-specific binary search |
| Tree comparison | Parallel recursion on both trees |
| Serialize/Deserialize | Pre-order traversal |
