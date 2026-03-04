using System;
using System.Collections.Generic;

namespace Ea.Workflowing
{
    /// <summary>
    /// 流程提供的全局连接弧集合
    /// </summary>
    public sealed class WorkflowTransitionCollection: IEnumerable<Transition>
    {
        private static readonly IList<Transition> EmptyTransitions = new List<Transition>().AsReadOnly();

        private readonly Dictionary<Comb, Transition> dictionary = new Dictionary<Comb, Transition>();
        private readonly Dictionary<Comb, IList<Transition>> afferents = new Dictionary<Comb, IList<Transition>>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="workflow"></param>
        internal WorkflowTransitionCollection(Workflow workflow)
        {
#if DEBUG
            Debug.AssertIsNotNull(workflow);
#endif

            Dictionary<Comb, List<Transition>> _afferents = new Dictionary<Comb, List<Transition>>();
            foreach(Activity activity in workflow.Activities)
            {
                foreach(Transition transition in activity.Transitions)
                {
                    dictionary.Add(transition.Id, transition);

                    List<Transition> transitions;
                    if (!_afferents.TryGetValue(transition.ToActivityId, out transitions))
                    {
                        _afferents.Add(transition.ToActivityId, transitions = new List<Transition>());
                    }
                    transitions.Add(transition);
                }
            }

            foreach(KeyValuePair<Comb, List<Transition>> pair in _afferents)
            {
                afferents.Add(pair.Key, pair.Value.AsReadOnly());
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Transition Get(Comb id)
        {
            return dictionary[id];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="transition"></param>
        /// <returns></returns>
        public bool TryGet(Comb id, out Transition transition)
        {
            return dictionary.TryGetValue(id, out transition);
        }

        /// <summary>
        /// 获取指向指定活动的入弧集合
        /// </summary>
        /// <returns></returns>
        public IList<Transition> GetAfferents(Comb toActivityId)
        {
            IList<Transition> transitions;
            return afferents.TryGetValue(toActivityId, out transitions) ? transitions : EmptyTransitions;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        IEnumerator<Transition> IEnumerable<Transition>.GetEnumerator()
        {
            return dictionary.Values.GetEnumerator();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return dictionary.Values.GetEnumerator();
        }
    }
}
