// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDCreateObjectPacket : IMessage<GDCreateObjectPacket>
    {
        private static readonly MessageParser<GDCreateObjectPacket> _parser = new MessageParser<GDCreateObjectPacket>(() => new GDCreateObjectPacket());
        
        public static MessageParser<GDCreateObjectPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDCreateObjectPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint vnum_;
        public uint Vnum
        {
            get { return vnum_; }
            set { vnum_ = value; }
        }

        private uint land_id_;
        public uint LandId
        {
            get { return land_id_; }
            set { land_id_ = value; }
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

        private float rot_x_;
        public float RotX
        {
            get { return rot_x_; }
            set { rot_x_ = value; }
        }

        private float rot_y_;
        public float RotY
        {
            get { return rot_y_; }
            set { rot_y_ = value; }
        }

        private float rot_z_;
        public float RotZ
        {
            get { return rot_z_; }
            set { rot_z_ = value; }
        }

        public GDCreateObjectPacket Clone() { return new GDCreateObjectPacket(this); }

        public GDCreateObjectPacket(GDCreateObjectPacket other) : this()
        {
            vnum_ = other.vnum_;
            land_id_ = other.land_id_;
            map_index_ = other.map_index_;
            x_ = other.x_;
            y_ = other.y_;
            rot_x_ = other.rot_x_;
            rot_y_ = other.rot_y_;
            rot_z_ = other.rot_z_;
        }

        public override bool Equals(object other) { return Equals(other as GDCreateObjectPacket); }
        
        public bool Equals(GDCreateObjectPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDCreateObjectPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
