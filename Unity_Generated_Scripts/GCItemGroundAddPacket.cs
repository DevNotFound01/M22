// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCItemGroundAddPacket : IMessage<GCItemGroundAddPacket>
    {
        private static readonly MessageParser<GCItemGroundAddPacket> _parser = new MessageParser<GCItemGroundAddPacket>(() => new GCItemGroundAddPacket());
        
        public static MessageParser<GCItemGroundAddPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCItemGroundAddPacket() { OnConstruction(); }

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

        private int z_;
        public int Z
        {
            get { return z_; }
            set { z_ = value; }
        }

        private uint vid_;
        public uint Vid
        {
            get { return vid_; }
            set { vid_ = value; }
        }

        private uint vnum_;
        public uint Vnum
        {
            get { return vnum_; }
            set { vnum_ = value; }
        }

        private uint count_;
        public uint Count
        {
            get { return count_; }
            set { count_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<int> sockets_ = new Google.Protobuf.Collections.RepeatedField<int>();
        public Google.Protobuf.Collections.RepeatedField<int> Sockets { get { return sockets_; } }

        private readonly Google.Protobuf.Collections.RepeatedField<TItemAttribute> attributes_ = new Google.Protobuf.Collections.RepeatedField<TItemAttribute>();
        public Google.Protobuf.Collections.RepeatedField<TItemAttribute> Attributes { get { return attributes_; } }

        public GCItemGroundAddPacket Clone() { return new GCItemGroundAddPacket(this); }

        public GCItemGroundAddPacket(GCItemGroundAddPacket other) : this()
        {
            x_ = other.x_;
            y_ = other.y_;
            z_ = other.z_;
            vid_ = other.vid_;
            vnum_ = other.vnum_;
            count_ = other.count_;
            sockets_.Add(other.sockets_);
            attributes_.Add(other.attributes_);
        }

        public override bool Equals(object other) { return Equals(other as GCItemGroundAddPacket); }
        
        public bool Equals(GCItemGroundAddPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCItemGroundAddPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
