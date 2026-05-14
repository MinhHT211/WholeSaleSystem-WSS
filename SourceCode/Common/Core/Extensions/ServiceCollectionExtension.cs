namespace Common.Core.Extensions
{
    public static class ServiceCollectionExtension
    {
        public static IServiceCollection ResolveAPIHandlerDependency(this IServiceCollection services, Assembly? selectedAssembly = null)
        {
            var loadedAssemblies = new List<Assembly>();
            if (selectedAssembly != null)
            {
                ResolveAssembly(services, selectedAssembly);
                return services;
            }
            else
            {
                var assemblies = AppDomain.CurrentDomain.GetAssemblies()
                    .Where(a => a.FullName.Contains(".API")).ToList();

                foreach (var assembly in assemblies)
                {
                    ResolveAssembly(services, assembly);
                }

                return services;
            }

            void ResolveAssembly(IServiceCollection services, Assembly assembly)
            {
                if (!loadedAssemblies.Contains(assembly))
                {
                    services
                        .AddScopedInterfaces("APIHandler", assembly);

                    loadedAssemblies.Add(assembly);
                }

                var refAssemblies = assembly
                    .GetReferencedAssemblies()
                    .Where(a => a.FullName.EndsWith("API"))
                    .Select(a => Assembly.Load(a))
                    .ToList();

                foreach (var refAssembly in refAssemblies.Distinct())
                {
                    ResolveAssembly(services, refAssembly);
                }
            }
        }

        public static IServiceCollection ResolveServiceHelperDependency(this IServiceCollection services, Assembly? selectedAssembly = null)
        {
            var loadedAssemblies = new List<Assembly>();
            if (selectedAssembly != null)
            {
                ResolveAssembly(services, selectedAssembly);
                return services;
            }
            else
            {
                var assemblies = AppDomain.CurrentDomain.GetAssemblies()
                    .Where(a => a.FullName.Contains(".API")).ToList();

                foreach (var assembly in assemblies)
                {
                    ResolveAssembly(services, assembly);
                }

                return services;
            }

            void ResolveAssembly(IServiceCollection services, Assembly assembly)
            {
                if (!loadedAssemblies.Contains(assembly))
                {
                    services
                        .AddScopedInterfaces("Helper", assembly)
                        .AddScopedInterfaces("Service", assembly)
                        .AddScopedInterfaces("Cache", assembly);

                    loadedAssemblies.Add(assembly);
                }

                var refAssemblies = assembly
                    .GetReferencedAssemblies()
                    .Where(a => a.FullName.EndsWith("API"))
                    .Select(a => Assembly.Load(a))
                    .ToList();

                foreach (var refAssembly in refAssemblies.Distinct())
                {
                    ResolveAssembly(services, refAssembly);
                }
            }
        }

        public static IServiceCollection AddScopedInterfaces(
            this IServiceCollection services,
            string interfaceSurfix,
            Assembly assembly)
        {
            var classTypes = assembly.GetTypes()
                .Where(t => t.IsClass && !t.IsAbstract && t.Name.EndsWith(interfaceSurfix))
                .ToArray();

            foreach (var classType in classTypes)
            {
                var interfaceType = classType.GetInterface("I" + classType.Name);
                if (interfaceType != null)
                {
                    services.AddScoped(interfaceType, classType);
                }
            }

            return services;
        }
    }
}
