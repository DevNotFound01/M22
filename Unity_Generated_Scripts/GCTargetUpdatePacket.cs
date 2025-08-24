// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCTargetUpdatePacket : IMessage<GCTargetUpdatePacket>
    {
        private static readonly MessageParser<GCTargetUpdatePacket> _parser = new MessageParser<GCTargetUpdatePacket>(() => new GCTargetUpdatePacket());
        
        public static MessageParser<GCTargetUpdatePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCTargetUpdatePacket() { OnConstruction(); }

        partial void OnConstruction();

        private int id_;
        public int Id
        {
            get { return id_; }
            set { id_ = value; }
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

        public GCTargetUpdatePacket Clone() { return new GCTargetUpdatePacket(this); }

        public GCTargetUpdatePacket(GCTargetUpdatePacket other) : this()
        {
            id_ = other.id_;
            x_ = other.x_;
            y_ = other.y_;
        }

        public override bool Equals(object other) { return Equals(other as GCTargetUpdatePacket); }
        
        public bool Equals(GCTargetUpdatePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCTargetUpdatePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
