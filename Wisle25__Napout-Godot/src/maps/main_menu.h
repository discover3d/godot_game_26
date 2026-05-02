#ifndef MAINMENU_H
#define MAINMENU_H

#include "godot_cpp/classes/node2d.hpp"

namespace godot
{

class MainMenu : public Node2D
{
    GDCLASS(MainMenu, Node2D)

public:
    MainMenu();

    // ===== Lifecycles ========== //

    virtual void _ready() override;

protected:
    // ===== Lifecycles ========== //

    static void _bind_methods();

private:
    // ===== Handlers ========== //

    void play();
    void quit();
};

}

#endif