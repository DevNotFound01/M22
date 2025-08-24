// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCDungeonDestinationPositionPacket : IMessage<GCDungeonDestinationPositionPacket>
    {
        private static readonly MessageParser<GCDungeonDestinationPositionPacket> _parser = new MessageParser<GCDungeonDestinationPositionPacket>(() => new GCDungeonDestinationPositionPacket());
        
        public static MessageParser<GCDungeonDestinationPositionPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCDungeonDestinationPositionPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint x_;
        public uint X
        {
            get { return x_; }
            set { x_ = value; }
        }

        private uint y_;
        public uint Y
        {
            get { return y_; }
            set { y_ = value; }
        }

        public GCDungeonDestinationPositionPacket Clone() { return new GCDungeonDestinationPositionPacket(this); }

        public GCDungeonDestinationPositionPacket(GCDungeonDestinationPositionPacket other) : this()
        {
            x_ = other.x_;
            y_ = other.y_;
        }

        public override bool Equals(object other) { return Equals(other as GCDungeonDestinationPositionPacket); }
        
        public bool Equals(GCDungeonDestinationPositionPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCDungeonDestinationPositionPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
