#include "main_menu.h"

#include "godot_cpp/classes/button.hpp"
#include "godot_cpp/classes/engine.hpp"
#include "godot_cpp/classes/scene_tree.hpp"

namespace godot
{

MainMenu::MainMenu()
{
    if (Engine::get_singleton()->is_editor_hint())
        set_process_mode(ProcessMode::PROCESS_MODE_DISABLED);
}

// ==================== Lifecycles ==================== //

void MainMenu::_bind_methods()
{
    // Methods
    ClassDB::bind_method(D_METHOD("play"), &MainMenu::play);
    ClassDB::bind_method(D_METHOD("quit"), &MainMenu::quit);
}

void MainMenu::_ready()
{
    // Setup button
    Button* play_btn = get_node<Button>(NodePath("PlayBtn"));
    Button* quit_btn = get_node<Button>(NodePath("QuitBtn"));

    /** bind signal and centerize buttons */
    real_t center_x = get_viewport_rect().get_size().x / 2.f;

    if (play_btn)
    {
        play_btn->set_position({ center_x, play_btn->get_position().y });
        play_btn->connect("pressed", Callable(this, "play"));
    }

    if (quit_btn)
    {
        quit_btn->set_position({ center_x, quit_btn->get_position().y });
        quit_btn->connect("pressed", Callable(this, "quit"));
    } 
}

// ==================== Handlers ==================== //

void MainMenu::play()
{
    get_tree()->change_scene_to_file("res://scenes/maps/level1.tscn");
}

void MainMenu::quit()
{
    get_tree()->quit();
}

}
