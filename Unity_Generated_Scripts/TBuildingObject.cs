// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class TBuildingObject : IMessage<TBuildingObject>
    {
        private static readonly MessageParser<TBuildingObject> _parser = new MessageParser<TBuildingObject>(() => new TBuildingObject());
        
        public static MessageParser<TBuildingObject> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public TBuildingObject() { OnConstruction(); }

        partial void OnConstruction();

        private uint id_;
        public uint Id
        {
            get { return id_; }
            set { id_ = value; }
        }

        private uint land_id_;
        public uint LandId
        {
            get { return land_id_; }
            set { land_id_ = value; }
        }

        private uint vnum_;
        public uint Vnum
        {
            get { return vnum_; }
            set { vnum_ = value; }
        }

        private uint map_index_;
        public uint MapIndex
        {
            get { return map_index_; }
            set { map_index_ = value; }
        }

        private int x_;
        public int X
        {
            get { return x_; }
            set { x_ = value; }
        }

        private int y_;
        public int Y
        {
            get { return y_; }
            set { y_ = value; }
        }

        private float x_rot_;
        public float XRot
        {
            get { return x_rot_; }
            set { x_rot_ = value; }
        }

        private float y_rot_;
        public float YRot
        {
            get { return y_rot_; }
            set { y_rot_ = value; }
        }

        private float z_rot_;
        public float ZRot
        {
            get { return z_rot_; }
            set { z_rot_ = value; }
        }

        private int life_;
        public int Life
        {
            get { return life_; }
            set { life_ = value; }
        }

        public TBuildingObject Clone() { return new TBuildingObject(this); }

        public TBuildingObject(TBuildingObject other) : this()
        {
            id_ = other.id_;
            land_id_ = other.land_id_;
            vnum_ = other.vnum_;
            map_index_ = other.map_index_;
            x_ = other.x_;
            y_ = other.y_;
            x_rot_ = other.x_rot_;
            y_rot_ = other.y_rot_;
            z_rot_ = other.z_rot_;
            life_ = other.life_;
        }

        public override bool Equals(object other) { return Equals(other as TBuildingObject); }
        
        public bool Equals(TBuildingObject other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(TBuildingObject other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
