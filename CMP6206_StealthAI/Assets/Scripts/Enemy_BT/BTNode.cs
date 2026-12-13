using System.Collections.Generic;

// The three fundamental return states for any Behaviour Tree node
public enum NodeState
{
    RUNNING,
    SUCCESS,
    FAILURE
}

public abstract class BTNode
{
    // Current state of the node after its last evaluation
    protected NodeState state;

    // Reference to the parent node in the tree hierarchy
    public BTNode parent;

    // List of child nodes (used by composite nodes such as Selector and Sequence)
    protected List<BTNode> children = new List<BTNode>();

    // Shared in-memory dictionary ("Blackboard") to exchange data between nodes
    private Dictionary<string, object> dataContext = new Dictionary<string, object>();

    public BTNode()
    {
        parent = null;
    }

    public BTNode(List<BTNode> children)
    {
        foreach (BTNode child in children)
        {
            Attach(child);
        }
    }

    // Attaches a child node and assigns this node as its parent
    private void Attach(BTNode child)
    {
        child.parent = this;
        children.Add(child);
    }

    // Abstract evaluation method implemented by each concrete node
    public abstract NodeState Evaluate();

    // Stores a value in the tree's blackboard memory (e.g., detected target reference)
    public void SetData(string key, object value)
    {
        dataContext[key] = value;
    }

    // Retrieves a value by searching upwards through the hierarchy to the root
    public object GetData(string key)
    {
        if (dataContext.TryGetValue(key, out object value))
        {
            return value;
        }

        BTNode node = parent;
        while (node != null)
        {
            object val = node.GetData(key);
            if (val != null) return val;
            node = node.parent;
        }

        return null;
    }

    // Removes a value from blackboard memory when it is no longer valid
    public bool ClearData(string key)
    {
        if (dataContext.ContainsKey(key))
        {
            dataContext.Remove(key);
            return true;
        }

        BTNode node = parent;
        while (node != null)
        {
            bool cleared = node.ClearData(key);
            if (cleared) return true;
            node = node.parent;
        }

        return false;
    }
}