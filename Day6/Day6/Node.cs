using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day6
{
    public class Node
    {
        private int id;

        private LinkedList<int> connections;

        public Node(int id)
        {
            ID = id;
            connections = new LinkedList<int>();
        }

        public int ID
        {
            get { return id; }
            set { id = value; }
        }

        public void AddConnection(Node to)
        {
            connections.AddLast(to.ID);
        }

        public LinkedList<int> GetConnections()
        {
            return connections;
        }
    }
}
