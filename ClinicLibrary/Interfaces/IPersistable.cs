using System;
using System.Collections.Generic;
using System.Text;

namespace ClinicLibrary.Interfaces;

/// <summary>Контракт сохранения/загрузки сущностей.</summary>
public interface IPersistable<T>
{
    T? Load(int id);
    void Save(T entity);
    IEnumerable<T> LoadAll();
}