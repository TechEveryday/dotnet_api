using DotnetApi.Models;
using System;
using System.Linq;
using DotnetApi.Repositories;

namespace DotnetApi.Services
{
  public class AppService
  {
    private readonly AppRepository _appRepository;

    public AppService(AppRepository appRepository)
    {
      _appRepository = appRepository;
    }

    public int create(App app)
    {
      if (!this.ValidateModel(app))
        throw new Exception("Invalid App model");

      return _appRepository.Create(app);
    }

    public int update(App app)
    {
      if (!this.ValidateModel(app))
        throw new Exception("Invalid App model");

      App existingApp = _appRepository.GetById(app.Id).FirstOrDefault();

      if (existingApp == null)
        throw new Exception("App not found");

      return _appRepository.Update(app);
    }

    public int delete(int id)
    {
      App existingApp = _appRepository.GetById(id).FirstOrDefault();

      if (existingApp == null)
        throw new Exception("App not found");

      return _appRepository.Delete(existingApp);
    }

    public App[] get()
    {
      return _appRepository.Get().ToArray();
    }

    public App[] getById(int id)
    {
      return _appRepository.GetById(id).ToArray();
    }

    /**
     * @param City appToValidate
     * @return bool - returns false if the model is invalid
     */
    public bool ValidateModel(App appToValidate)
    {
      return appToValidate != null
          // && appToValidate.Id != 0
          && appToValidate.Name != null;
    }
  }
}
