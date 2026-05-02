#ifndef PLAYERCONTROLLER_H
#define PLAYERCONTROLLER_H

#include "godot_cpp/classes/node.hpp"

namespace godot
{

class Camera2D;
class Camera3D;

class PlayerController : public Node
{
    GDCLASS(PlayerController, Node)

public:
    PlayerController();

protected:
    // ===== Lifecycles ========== //

    static void _bind_methods();

private:
    // ===== Camera Manager ========== //

    union
    {
        Camera2D* camera_2d;
        Camera3D* camera_3d;
    };
};

}

#endif