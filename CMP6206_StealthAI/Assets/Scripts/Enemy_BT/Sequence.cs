using System.Collections.Generic;

public class Sequence : BTNode
{
    public Sequence() : base() { }
    public Sequence(List<BTNode> children) : base(children) { }

    public override NodeState Evaluate()
    {
        foreach (BTNode node in children)
        {
            switch (node.Evaluate())
            {
                case NodeState.FAILURE:
                    // If any step fails, abort the entire sequence
                    state = NodeState.FAILURE;
                    return state;
                case NodeState.SUCCESS:
                    // Step succeeded; continue evaluating the next child
                    continue;
                case NodeState.RUNNING:
                    // Step is still in progress; wait for it to finish
                    state = NodeState.RUNNING;
                    return state;
                default:
                    state = NodeState.SUCCESS;
                    return state;
            }
        }

        // All steps in the sequence succeeded
        state = NodeState.SUCCESS;
        return state;
    }
}