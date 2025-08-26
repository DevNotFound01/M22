// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCShopSignPacket : IMessage<GCShopSignPacket>
    {
        private static readonly MessageParser<GCShopSignPacket> _parser = new MessageParser<GCShopSignPacket>(() => new GCShopSignPacket());
        
        public static MessageParser<GCShopSignPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCShopSignPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint vid_;
        public uint Vid
        {
            get { return vid_; }
            set { vid_ = value; }
        }

        private Google.Protobuf.ByteString sign_;
        public Google.Protobuf.ByteString Sign
        {
            get { return sign_; }
            set { sign_ = value; }
        }

        private float red_;
        public float Red
        {
            get { return red_; }
            set { red_ = value; }
        }

        private float green_;
        public float Green
        {
            get { return green_; }
            set { green_ = value; }
        }

        private float blue_;
        public float Blue
        {
            get { return blue_; }
            set { blue_ = value; }
        }

        private uint style_;
        public uint Style
        {
            get { return style_; }
            set { style_ = value; }
        }

        public GCShopSignPacket Clone() { return new GCShopSignPacket(this); }

        public GCShopSignPacket(GCShopSignPacket other) : this()
        {
            vid_ = other.vid_;
            sign_ = other.sign_;
            red_ = other.red_;
            green_ = other.green_;
            blue_ = other.blue_;
            style_ = other.style_;
        }

        public override bool Equals(object other) { return Equals(other as GCShopSignPacket); }
        
        public bool Equals(GCShopSignPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCShopSignPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
