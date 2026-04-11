namespace TaxiNow.Interfaces;

using System;
using System.Collections.Generic;
public interface IRepository<T>
{
    List<T> GetAll();
    void SaveAll(List<T> items);
    void Add(T item);
    T? GetBy(Func<T, bool> predicate);
}