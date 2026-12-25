# REPORT.md - Individual Assignment

Keep this concise and specific to your implementation.

## 1\. Initial analysis

* How are locations and connections represented in the baseline?

As entries in 2 seperate lists.

* Which operations appear frequent?

Finding connections.

* Which operation(s) do you predict may scale poorly?

Looking through the entire lists 1 by 1.

* What will you investigate first?

The lists.



## 2\. Data representation

Describe important changes/retained choices, operations affected, and time/memory trade-offs.

I replaced the previous for loops with a dictionary, which makes the search for both location and connections significantly faster (a reduction from 425 ms to 0 ms). This uses up slightly more memory but considering the time gain it is worth it.



First benchmark
Note: Nothing has been touched.
Locations: 2500
Connections: 9800
Iterations: 5000
Elapsed: 425 ms
Checksum: 6267100
Analysis: Checking every single thing on the array is wasting a bunch of computing power. Make it only check for the one its looking for.

Second benchmark
Note: Modified location id search.
Locations: 2500
Connections: 9800
Iterations: 5000
Elapsed: 373 ms
Checksum: 6267100
Analysis: Elapsed time reduced by 50 ms. Applying the same logic to connections should reduce it drastically.

Third benchmark
Note: Modified outgoing connection search.
Locations: 2500
Connections: 9800
Iterations: 5000
Elapsed: 0 ms
Checksum: 6267100
Analysis: Elapsed time is 0 ms, further optmiization is borderline impossible and or pointless.



## 3\. Algorithms and adaptation

Explain your route finder at a useful high level and how the travel-budget query adapts the same ideas.

Dijkstra's algorithm compares its neighboring nodes thruogh a MinPriorityQueue and moves towards the lowest priority one repeatedly while recording the cost of travel through the route until it reaches its goal node where it then moves back to the start and repeats this process,
replacing any nodes travel cost with a lower one where applicable. Once all routes to the goal have been checked it returns the cheapest route by going back through the route with the best cost. The reason we can safely terminate the search once we reach the goal is because due to how it compares routes.
We know if it can reach a location, then that location has connections back to the start. Additionally we can safely determine all other paths have been exhausted or are higher cost.

With the travel-budget query you do the same thing but cut any routes short if the cost becomes greater than the budget.



## 4\. Complexity

|Operation|Your representation/algorithm|Complexity|Short explanation|
|-|-|-|-|
|Find location by ID|Dictionary|O(1)|Grabs right one instantly.|
|Get outgoing connections|Dictionary|O(1)|Grabs list of outgoing connections connected to the chosen location.|
|Priority queue enqueue|MinHeap|O(log n)|It enqueues entries by sorting them down a list so the new entry doesnt get placed after a higher priority entry|
|Priority queue dequeue-min|MinHeap|O(Log n)|It Dequeues by removing entry 0 in the list and replacing it with one of its 2 children.|
|Route finding|Dijkstra's Algorithm|O(|v|

## 5\. Correctness and testing

Important tests/edge cases and what they demonstrate.

There is a test for checking how the minheap handles a single entry. Demonstrates that it works.

There is a test for checking that you cant deque nothing from the MinHeap. Demonstrates that it does throw and exception.

There is a test for checking that Dijkstra's algorithm takes the correct path, with the correct cost. Demonstrates that Dijkstra's algorithm gets the cheapest route.

There is a test for checking that the start node has 0 travel cost. Demonstrates that the route wont cost more than it should.

There is a test for checking that Dijkstra's algorithm checks every available route. Demonstrates that the algorithm doesnt just check one or two paths.

There is a test for checking that the algorithm doesnt reach nodes that outcost its budget. Demonstrates that it only moves through routes it can afford.



## 6\. Performance investigation

Record reproducible before/after measurements for loading/preparation, repeated runtime work, and relevant allocation behavior. Explain what changed and why.



First benchmark
Note: Nothing has been touched.
Locations: 2500
Connections: 9800
Iterations: 5000
Elapsed: 425 ms
Checksum: 6267100
Analysis: Checking every single thing on the array is wasting a bunch of computing power. Make it only check for the one its looking for.

Second benchmark
Note: Modified location id search.
Locations: 2500
Connections: 9800
Iterations: 5000
Elapsed: 373 ms
Checksum: 6267100
Analysis: Elapsed time reduced by 50 ms. Applying the same logic to connections should reduce it drastically.

Third benchmark
Note: Modified outgoing connection search.
Locations: 2500
Connections: 9800
Iterations: 5000
Elapsed: 0 ms
Checksum: 6267100
Analysis: Elapsed time is 0 ms, further optmiization is borderline impossible and or pointless.



we can compare the data from before. Now that we have added the entire routefinder system it has an expected uptick in elapsed time. For the amount of iterations and size the elapsed time is expected.



Locations: 2500
Connections: 9800
Iterations: 5000
Elapsed: 38025 ms
Checksum: 109935119





Here below we have comparisons of memory usage before and after the changes to the code.



memory usage - first version

&#x20;           //with 10.000 iterations of worldsample

&#x20;           //30400512

&#x20;           //with 1000 iterations of worldsample

&#x20;           //18038784

&#x20;           //with 1 iteration of worldsample

&#x20;           //16494592



memory usage - finished version

&#x20;           //with 10.000 iterations of worldsample

&#x20;           //31633408

&#x20;           //with 1000 iterations of worldsample

&#x20;           //19320832

&#x20;           //with 1 iteration of worldsample

&#x20;           //16781312



preparation time - first version

&#x20;           //with 10.000 iterations of worldsample

&#x20;           //8,9091ms

&#x20;           //with 1000 iterations of worldsample

&#x20;           //1,3427ms

&#x20;           //with 1 iteration of worldsample

&#x20;           //0,5024ms



preparation time - finished version

&#x20;           //with 10.000 iterations of worldsample

&#x20;           //15,5385ms

&#x20;           //with 1000 iterations of worldsample

&#x20;           //2,4733ms

&#x20;           //with 1 iteration of worldsample

&#x20;           //0,7153ms



As can be seen, while the processes run faster and better, it has resulted in an uptick in memory usage and initial load time, since it is handling alot of the information just on start instead of repeatedly throughout the process. In our example this tradeoff is completely fine, and preferable to the alternative. This tradeoff is especially good as the difference between the initial and finished versions memory usage and preparation time are minimal.





## 7\. Development reflection

Describe one bug, wrong assumption, failed approach, or surprising result and how you investigated it.

While I was working on my minheap I accidentally made it put the highest priority entry first which caused it to no longer function as intended. I found this out through the supplied test and investigated it through discussion with others and reading through the problem code.

## 8\. Tools and AI assistance

Briefly describe relevant assistance, if any.

I got assistance from multiple classmates for different parts of the assignment.

## 9\. VG extension

Only if attempting VG: heuristic, traversal constraints, correctness, and Dijkstra/A\* comparison.

