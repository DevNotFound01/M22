// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCNPCListPacket : IMessage<GCNPCListPacket>
    {
        private static readonly MessageParser<GCNPCListPacket> _parser = new MessageParser<GCNPCListPacket>(() => new GCNPCListPacket());
        
        public static MessageParser<GCNPCListPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCNPCListPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint type_;
        public uint Type
        {
            get { return type_; }
            set { type_ = value; }
        }

        private Google.Protobuf.ByteString name_;
        public Google.Protobuf.ByteString Name
        {
            get { return name_; }
            set { name_ = value; }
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

        private uint race_;
        public uint Race
        {
            get { return race_; }
            set { race_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<Position> positions_ = new Google.Protobuf.Collections.RepeatedField<Position>();
        public Google.Protobuf.Collections.RepeatedField<Position> Positions { get { return positions_; } }

        public GCNPCListPacket Clone() { return new GCNPCListPacket(this); }

        public GCNPCListPacket(GCNPCListPacket other) : this()
        {
            type_ = other.type_;
            name_ = other.name_;
            x_ = other.x_;
            y_ = other.y_;
            race_ = other.race_;
            positions_.Add(other.positions_);
        }

        public override bool Equals(object other) { return Equals(other as GCNPCListPacket); }
        
        public bool Equals(GCNPCListPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCNPCListPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
