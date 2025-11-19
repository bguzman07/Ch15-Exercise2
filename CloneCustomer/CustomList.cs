using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections;

namespace CloneCustomer
{
    public class CustomList<T> : IEnumerable<T>
    {
        private List<T> list = new();

        public void Add(T item) => list.Add(item);
         
        public int Count { get { return list.Count; } }

        public T this[int i] => list[i];
        public IEnumerator<T> GetEnumerator()
        {
            foreach (T item in list) 
                yield return item;
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            throw new NotImplementedException();
        }
    }
}
