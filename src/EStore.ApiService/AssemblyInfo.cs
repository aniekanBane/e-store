using System.Runtime.CompilerServices;

using Vogen;

[assembly: InternalsVisibleTo("EStore.UnitTests")]
[assembly: VogenDefaults(staticAbstractsGeneration:
    StaticAbstractsGeneration.MostCommon | StaticAbstractsGeneration.InstanceMethodsAndProperties)]
