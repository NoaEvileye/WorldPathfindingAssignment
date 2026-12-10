using System;
using System.Collections.Generic;

namespace FrontierDispatch.Core
{
    // Assignment Phase 3. Implement as a binary min-heap.

    /// <summary>
    /// A minimum-priority queue implemented as a binary min-heap.
    ///
    /// Items with lower integer priority values should be returned before
    /// items with higher priority values.
    ///
    /// This class is intentionally incomplete in the assignment starter.
    /// </summary>
    public sealed class MinPriorityQueue<T>
    {
        // The list stores the physical representation of the binary heap.
        // Your implementation is responsible for preserving the min-heap invariant.
        private readonly List<Entry> _heap = new List<Entry>();

        /// <summary>
        /// Number of items currently stored in the queue.
        /// </summary>
        public int Count => _heap.Count;

        /// <summary>
        /// Adds an item with the supplied priority.
        /// Lower priority values are removed before higher priority values.
        /// </summary>
        public void Enqueue(T item, int priority)
        {

            _heap.Add(new (item, priority));

            SiftUp(_heap.Count - 1);
            
        }

        /// <summary>
        /// Returns the minimum-priority item without removing it.
        /// </summary>
        /// <exception cref="InvalidOperationException">
        /// Thrown when the queue is empty.
        /// </exception>
        public T Peek()
        {
            // TODO: return the current minimum without changing the queue.

            if (_heap.Count == 0)
            {
                throw new InvalidOperationException("The dispatch queue is empty.");
            }

            return _heap[0].Item;


        }
        public int PeekPriority()
        {
            // TODO: return the current minimum without changing the queue.

            if (_heap.Count == 0)
            {
                throw new InvalidOperationException("The dispatch queue is empty.");
            }

            return _heap[0].Priority;


        }

        /// <summary>
        /// Removes and returns the minimum-priority item.
        /// </summary>
        /// <exception cref="InvalidOperationException">
        /// Thrown when the queue is empty.
        /// </exception>
        public T Dequeue()
        {

            if (_heap.Count == 0)
            {
                throw new InvalidOperationException("The dispatch queue is empty.");
            }

            var beingRemoved = _heap[0];

            var lastIndex = _heap.Count - 1;

            Swap(lastIndex, 0);

            _heap.Remove(_heap[lastIndex]);

            SiftDown(0);

            return beingRemoved.Item;
        }

        private void SiftUp(int index)
        {
            while (index > 0)
            {

                int parent = ParentIndex(index);
                if (_heap[parent].Priority < _heap[index].Priority)
                {
                    return;

                }
                    Swap(parent, index);
                    index = parent;
            }


        }

        private void SiftDown(int index)
        {
            // TODO:
            // Compare the current entry with its children.
            // If a child should come first, swap with the smaller-priority child.

            while(true)
            {
                int LeftChild = LeftChildIndex(index);
                int RightChild = RightChildIndex(index);
                int LowerPriorityChild = -1;

                if (RightChild >= _heap.Count)
                {
                    if (LeftChild >= _heap.Count)
                    {
                        return;
                    }
                    else
                    {
                        LowerPriorityChild = LeftChild;
                        if (_heap[LowerPriorityChild].Priority <= _heap[index].Priority)
                        {
                            Swap(LowerPriorityChild, index);
                            index = LowerPriorityChild;
                        }
                        return;
                    }

                }
                


                if (_heap[LeftChild].Priority <= _heap[RightChild].Priority && LowerPriorityChild == -1)
                    LowerPriorityChild = LeftChild;
                else if (LowerPriorityChild == -1)
                    LowerPriorityChild = RightChild;

                if(_heap[LowerPriorityChild].Priority <= _heap[index].Priority && LowerPriorityChild > -1)
                {
                    Swap(LowerPriorityChild, index);
                    index = LowerPriorityChild;
                }
                else
                    return;
            }






        }

        /// <summary>
        /// Stores one item together with the priority used by the heap.
        /// </summary>
        public readonly struct Entry
        {
            public Entry(T item, int priority)
            {
                Item = item;
                Priority = priority;
            }

            public T Item { get; }
            public int Priority { get; }
        }

        private static int ParentIndex(int index)
        {
            return (index - 1) / 2;
        }

        private static int LeftChildIndex(int index)
        {
            return 2 * index + 1;
        }

        private static int RightChildIndex(int index)
        {
            return 2 * index + 2;
        }

        private void Swap(int a, int b)
        {
            var temp = _heap[a];
            _heap[a] = _heap[b];
            _heap[b] = temp;

         
        }
    }
}
