using System.Collections.Generic;

public class Selector : BTNode
{
    public Selector() : base() { }
    public Selector(List<BTNode> children) : base(children) { }

    public override NodeState Evaluate()
    {
        foreach (BTNode node in children)
        {
            switch (node.Evaluate())
            {
                case NodeState.FAILURE:
                    // If this branch cannot succeed, evaluate the next child
                    continue;
                case NodeState.SUCCESS:
                    state = NodeState.SUCCESS;
                    return state;
                case NodeState.RUNNING:
                    state = NodeState.RUNNING;
                    return state;
                default:
                    continue;
            }
        }

        // All child branches failed
        state = NodeState.FAILURE;
        return state;
    }
}