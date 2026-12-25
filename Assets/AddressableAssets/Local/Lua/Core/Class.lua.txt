-- Small class/constructor convention adapted from the reference project's Lua base.
-- Constructors explicitly call the base constructor when required.
local function class(base)
    local cls = { super = base }
    cls.__index = cls
    setmetatable(cls, {
        __index = base,
        __call = function(type, ...)
            local instance = setmetatable({}, type)
            if instance.ctor then instance:ctor(...) end
            return instance
        end,
    })
    return cls
end

return class
