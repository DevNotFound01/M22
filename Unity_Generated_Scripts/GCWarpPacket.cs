// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCWarpPacket : IMessage<GCWarpPacket>
    {
        private static readonly MessageParser<GCWarpPacket> _parser = new MessageParser<GCWarpPacket>(() => new GCWarpPacket());
        
        public static MessageParser<GCWarpPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCWarpPacket() { OnConstruction(); }

        partial void OnConstruction();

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

        private int addr_;
        public int Addr
        {
            get { return addr_; }
            set { addr_ = value; }
        }

        private uint port_;
        public uint Port
        {
            get { return port_; }
            set { port_ = value; }
        }

        public GCWarpPacket Clone() { return new GCWarpPacket(this); }

        public GCWarpPacket(GCWarpPacket other) : this()
        {
            x_ = other.x_;
            y_ = other.y_;
            addr_ = other.addr_;
            port_ = other.port_;
        }

        public override bool Equals(object other) { return Equals(other as GCWarpPacket); }
        
        public bool Equals(GCWarpPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCWarpPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
