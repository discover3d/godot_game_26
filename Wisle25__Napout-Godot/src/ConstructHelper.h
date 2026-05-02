#ifndef CONSTRUCTHELPER_H
#define CONSTRUCTHELPER_H

#include "godot_cpp/classes/node.hpp"

namespace godot
{

class ConstructHelper
{
public:

    /**
     * Creating sub-node and immediately add to the root  
     * 
     * @param name  Name of the sub-node
     * @param owner Owner, this will also expose the node to editor
     */
    template <class T>
    static T* create_node(String name, Node* owner)
    {
        // Try to find existing node first
        Node* existing = owner->find_child(name);

        if (existing) return Object::cast_to<T>(existing);

        // If its really not existed, construct a new one
        T* new_node = memnew(T);
        new_node->set_name(name);
        owner   ->add_child(new_node, false, Node::INTERNAL_MODE_FRONT);
        new_node->set_owner(owner);

        return new_node;
    }

    /**
     * Creating sub-node and add to the parent instead of root  
     * 
     * @param name   Name of the sub-node
     * @param owner  Owner, this will also expose the node to editor
     * @param parent Parent of the sub-node
     */
    template <class T>
    static T* create_node(String name, Node* owner, Node* parent)
    {
        // Try to find existing node first
        Node* existing = owner->find_child(name);

        if (existing) return Object::cast_to<T>(existing);

        // If its really not existed, construct a new one
        T* new_node = memnew(T);
        new_node->set_name(name);
        parent  ->add_child(new_node);
        new_node->set_owner(owner);

        return new_node;
    }
};

}

#endif