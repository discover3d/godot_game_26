#include "register_types.h"

#include "gdextension_interface.h"
#include "godot_cpp/core/defs.hpp"
#include "godot_cpp/core/class_db.hpp"
#include "godot_cpp/godot.hpp"

// Module to register
#include "maps/main_menu.h"

namespace godot
{

void initialize_main_module(ModuleInitializationLevel lvl)
{
    if (lvl != MODULE_INITIALIZATION_LEVEL_SCENE) return;

    ClassDB::register_class<MainMenu>();
}

void uninitialize_main_module(ModuleInitializationLevel lvl)
{
    if (lvl != MODULE_INITIALIZATION_LEVEL_SCENE) return;

}

extern "C"
{
    GDExtensionBool GDE_EXPORT main_module_init(
        GDExtensionInterfaceGetProcAddress get_proc_address,
        const GDExtensionClassLibraryPtr lib,
        GDExtensionInitialization* init
    )
    {
        GDExtensionBinding::InitObject init_obj(get_proc_address, lib, init);

        init_obj.register_initializer(initialize_main_module);
        init_obj.register_terminator(uninitialize_main_module);
        init_obj.set_minimum_library_initialization_level(MODULE_INITIALIZATION_LEVEL_SCENE);

        return init_obj.init();
    }
}

}