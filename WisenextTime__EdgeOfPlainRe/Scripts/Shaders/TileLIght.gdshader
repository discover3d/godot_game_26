shader_type canvas_item;
uniform sampler2D LightTexture;
uniform vec3 LightColor : source_color = vec3(1,1,1);

void fragment()
{
	if(texture(LightTexture,UV).a != 0.)
	{
		vec3 light = texture(LightTexture,UV).r * LightColor * 10.;
		COLOR *= vec4(light,1);
	}
}	

