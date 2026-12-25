using FrontierDispatch.Core;
using Microsoft.Extensions.DependencyModel;
using NUnit.Framework;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using static Microsoft.ApplicationInsights.MetricDimensionNames.TelemetryContext;

namespace FrontierDispatch.Tests
{
    /// <summary>
    /// Small contract examples for later assignment phases.
    ///
    /// These are not an exhaustive assignment test suite.
    /// Students are expected to enable the relevant tests as they reach each
    /// phase and add meaningful tests of their own, including edge cases.
    /// </summary>
    public sealed class AssignmentStarterTests
    {
        // These tests document later assignment contracts without making the
        // untouched baseline red. Remove Ignore when you reach the named phase.

        [Test]
        public void PriorityQueue_EnqueueAndDequeue_ReturnsLowestPriorityFirst()
        {
            var queue = new MinPriorityQueue<string>();
            queue.Enqueue("expensive", 9);
            queue.Enqueue("cheap", 2);
            queue.Enqueue("medium", 5);
            Assert.That(queue.Dequeue(), Is.EqualTo("cheap"));
        }

        [Test]
        public void PriorityQueue_EnqueueAndDequeue_ReturnsCorrectOrder()
        {
            var queue = new MinPriorityQueue<string>();
            queue.Enqueue("expensive", 9);
            queue.Enqueue("cheap", 2);
            queue.Enqueue("medium", 5);
            queue.Enqueue("very expensive", 20);
            queue.Enqueue("somewhat cheap", 3);

            var dequeued = new string[queue.Count];
            for (var i = 0; i < dequeued.Length; i++)
            {
                dequeued[i] = queue.Dequeue();
            }

            Assert.That(dequeued,
                Is.EqualTo(
                    ["cheap", "somewhat cheap", "medium", "expensive", "very expensive"]));
        }

        [Test]
        public void PriorityQueue_EnqueueAndDequeue_HandlesSingleElement()
        {
            var queue = new MinPriorityQueue<int>();
            queue.Enqueue(1, 9);

            Assert.That(queue.Dequeue(), Is.EqualTo(1));
        }

        [Test]
        public void PriorityQueue_EnqueueAndDequeue_ThrowsWhenEmpty()
        {
            var queue = new MinPriorityQueue<string>();
            Assert.Throws<InvalidOperationException>(() => { queue.Dequeue(); });
            Assert.Throws<InvalidOperationException>(() => { queue.Peek(); });
        }

        [Test]
        public void Dijkstra_ReturnsZeroCostRoute()
        {
            var finder = new DijkstraRouteFinder(WorldDatasetFactory.CreateSmall());
            RouteResult result = finder.FindRoute(0, 0);
            Assert.That(result.Found, Is.True);
            Assert.That(result.TotalCost, Is.EqualTo(0));
            Assert.That(result.LocationIds, Is.EqualTo([0]));
        }

        [Test]
        public void Dijkstra_CorrectPathAndCost()
        {
            var finder = new DijkstraRouteFinder(SampleWorldFactory.CreateSmall());
            RouteResult result = finder.FindRoute(101, 734);
            Assert.That(result.Found, Is.True);
            Assert.That(result.TotalCost, Is.EqualTo(14));
            Assert.That(result.LocationIds, Is.EqualTo([101, 310, 512, 734]));
        }

        [Test]
        public void Reachability_ZeroBudget_IncludesStartAtZeroCost()
        {
            var query = new ReachabilityQuery(WorldDatasetFactory.CreateSmall());
            var result = query.FindReachable(0, 0);
            Assert.That(result.ContainsKey(0), Is.True);
            Assert.That(result[0], Is.EqualTo(0));
        }

        [Test]
        public void Reachability_InfiniteBudget_FindsEverything()
        {
            var query = new ReachabilityQuery(SampleWorldFactory.CreateSmall());
            var result = query.FindReachable(101, int.MaxValue);
            Assert.That(result.Keys, Is.EqualTo([
                101,
                205,
                310,
                901,
                512,
                734
            ]));
        }

        [Test]
        public void Reachability_LimitedBudget_FindsNearby()
        {
            var query = new ReachabilityQuery(SampleWorldFactory.CreateSmall());
            var result = query.FindReachable(205, 7);
            Assert.That(result.Keys, Is.EqualTo([
                205,
                101,
                310,
                901,
                512
            ]));
        }

        [Test]
        public void PriorityQueue_MemoryUsage()
        {

            for (int i = 0; i < 1000; i++)
            {
                new WorldQueries(SampleWorldFactory.CreateSmall());
            }
            

            Process currentProcess = Process.GetCurrentProcess();
            long memory = currentProcess.PrivateMemorySize64;

            TestContext.WriteLine(memory);

            //with 10.000 iterations of all
            //31424512
            //with 1 iteration of all
            //16302080

            //with 10.000 iterations of priority queue
            //19230720
            //with 1 iteration of priority queue
            //16351232

            //with 10.000 iterations of worldsample
            //31633408
            //with 1000 iterations of worldsample
            //19320832
            //with 1 iteration of worldsample
            //16781312



        }

        [Test]
        public void PriorityQueue_StartLoadTime()
        {

            var watch = Stopwatch.StartNew();

            for (int i = 0; i < 1; i++)
            {
                new WorldQueries(SampleWorldFactory.CreateSmall());

            }

            watch.Stop();

            TestContext.WriteLine($"The Execution time of the program is {watch.Elapsed.TotalMilliseconds}ms");



            //with 10.000 iterations of worldsample
            //15ms
            //with 1000 iterations of worldsample
            //2ms
            //with 1 iteration of worldsample
            //0ms

        }




    }
}
