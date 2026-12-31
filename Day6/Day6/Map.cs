using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day6
{
    public class Map
    {
        private LinkedList<Node> nodes;

        public Map()
        {
            nodes = new LinkedList<Node>();
        }

        public void AddNode(int id)
        {
            nodes.AddLast(new Node(id));
        }

        public Node GetNodeByID(int id)
        {
            foreach (Node node in nodes)
            {
                if (id.CompareTo(node.ID) == 0)
                    return node;
            }
            return null;
        }

        public void MakeConnection(int id1, int id2)
        {
            Node node1 = GetNodeByID(id1);
            Node node2 = GetNodeByID(id2);

            if (node1 != null && node2 != null)
            {
                node1.AddConnection(node2);
                node2.AddConnection(node1);
            }
            else
                Console.WriteLine("node not found");
        }

        public LinkedList<Node> GetAllNodes()
        {
            return nodes;
        }
    }
}
